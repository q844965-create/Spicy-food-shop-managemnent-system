using MySql.Data.MySqlClient;
using nawab_sweets.Data;
using nawab_sweets.Model_classes;
using nawab_sweets.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace nawab_sweets.Services
{
    internal class OrderLineRequest
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }

    internal class OrderService
    {
        private readonly IOrderRepository _orderRepo;
        private readonly IProductRepository _productRepo;

        public OrderService(IOrderRepository orderRepo, IProductRepository productRepo)
        {
            _orderRepo = orderRepo;
            _productRepo = productRepo;
        }

        public async Task<Order> PlaceOrderAsync(int customerId, List<OrderLineRequest> lines, decimal discount = 0, OrderStatus status = OrderStatus.Pending)
        {
            if (lines == null || lines.Count == 0)
                throw new ArgumentException("An order needs at least one item.");

            var products = new Dictionary<int, Product>();
            decimal total = 0;
            var orderDate = DateTime.Now;

            using (var conn = DatabaseHandler.Create())
            {
                await conn.OpenAsync();
                
                
                using (var tx = await conn.BeginTransactionAsync())
                {
                    try
                    {
                        
                        foreach (var line in lines)
                        {
                            const string selSql = @"SELECT ProductId, ProductName, ProductPrice, ProductStock 
                                                    FROM Products WHERE ProductId = @Id FOR UPDATE";
                            using (var selCmd = new MySqlCommand(selSql, conn, tx))
                            {
                                selCmd.Parameters.AddWithValue("@Id", line.ProductId);
                                using (var reader = (MySqlDataReader)await selCmd.ExecuteReaderAsync())
                                {
                                    if (!await reader.ReadAsync())
                                        throw new InvalidOperationException($"Product {line.ProductId} does not exist.");

                                    var product = new Product
                                    {
                                        ProductId = reader.GetInt32("ProductId"),
                                        ProductName = reader.GetString("ProductName"),
                                        ProductPrice = reader.GetDecimal("ProductPrice"),
                                        ProductStock = reader.GetInt32("ProductStock")
                                    };

                                    if (product.ProductStock < line.Quantity)
                                        throw new InvalidOperationException(
                                            $"Not enough stock for '{product.ProductName}': requested {line.Quantity}, only {product.ProductStock} available.");

                                    products[line.ProductId] = product;
                                    total += product.ProductPrice * line.Quantity;
                                }
                            }
                        }

                        decimal finalAmount = total - discount;

                        // 2. INSERT Order
                        int newOrderId;
                        const string insOrder = @"INSERT INTO Orders (CustomerId, TotalAmount, TotalDiscount, FinalAmount, OrderDate, OrderStatus)
                                                  VALUES (@CustomerId, @TotalAmount, @TotalDiscount, @FinalAmount, @OrderDate, @OrderStatus);
                                                  SELECT LAST_INSERT_ID();";
                        using (var insCmd = new MySqlCommand(insOrder, conn, tx))
                        {
                            insCmd.Parameters.AddWithValue("@CustomerId", customerId);
                            insCmd.Parameters.AddWithValue("@TotalAmount", total);
                            insCmd.Parameters.AddWithValue("@TotalDiscount", discount);
                            insCmd.Parameters.AddWithValue("@FinalAmount", finalAmount);
                            insCmd.Parameters.AddWithValue("@OrderDate", orderDate);
                            insCmd.Parameters.AddWithValue("@OrderStatus", (int)status);
                            newOrderId = Convert.ToInt32(await insCmd.ExecuteScalarAsync());
                        }

                        // 3. INSERT OrderItems & UPDATE Stock
                        foreach (var line in lines)
                        {
                            var product = products[line.ProductId];

                            const string insItem = @"INSERT INTO OrderItems (OrderId, ProductId, Quantity, UnitPriceAtSale)
                                                     VALUES (@OrderId, @ProductId, @Quantity, @UnitPriceAtSale)";
                            using (var itemCmd = new MySqlCommand(insItem, conn, tx))
                            {
                                itemCmd.Parameters.AddWithValue("@OrderId", newOrderId);
                                itemCmd.Parameters.AddWithValue("@ProductId", line.ProductId);
                                itemCmd.Parameters.AddWithValue("@Quantity", line.Quantity);
                                itemCmd.Parameters.AddWithValue("@UnitPriceAtSale", product.ProductPrice);
                                await itemCmd.ExecuteNonQueryAsync();
                            }

                            const string updStock = @"UPDATE Products SET ProductStock = ProductStock - @Qty WHERE ProductId = @ProductId";
                            using (var stockCmd = new MySqlCommand(updStock, conn, tx))
                            {
                                stockCmd.Parameters.AddWithValue("@Qty", line.Quantity);
                                stockCmd.Parameters.AddWithValue("@ProductId", line.ProductId);
                                await stockCmd.ExecuteNonQueryAsync();
                            }
                        }

                       
                        await tx.CommitAsync();

                        return new Order
                        {
                            OrderId = newOrderId,
                            CustomerId = customerId,
                            TotalAmount = total,
                            TotalDiscount = discount,
                            FinalAmount = finalAmount,
                            OrderDate = orderDate,
                            OrderStatus = status
                        };
                    }
                    catch
                    {
                        await tx.RollbackAsync();
                        throw;
                    }
                }
            }
        }
    }
}
