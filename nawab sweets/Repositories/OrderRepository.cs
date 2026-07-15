using MySql.Data.MySqlClient;
using nawab_sweets.Model_classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nawab_sweets.Repositories.Interfaces;
using nawab_sweets.Data;

namespace nawab_sweets.Repositories
{
    internal class OrderRepository:IOrderRepository
    {
        public async Task<Order> GetByIdAsync(int orderId)
        {
            const string sql = @"SELECT OrderId, CustomerId, TotalAmount, TotalDiscount, FinalAmount, OrderDate, OrderStatus
                                  FROM Orders WHERE OrderId = @OrderId";
            using (var conn = DatabaseHandler.Create())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@OrderId", orderId);
                await conn.OpenAsync();
                using (var reader = (MySqlDataReader) await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        return new Order
                        {
                            OrderId = reader.GetInt32("OrderId"),
                            CustomerId = reader.GetInt32("CustomerId"),
                            TotalAmount = reader.GetDecimal("TotalAmount"),
                            TotalDiscount = reader.GetDecimal("TotalDiscount"),
                            FinalAmount = reader.GetDecimal("FinalAmount"),
                            OrderDate = reader.GetDateTime("OrderDate"),
                            OrderStatus = (OrderStatus)reader.GetInt32("OrderStatus")
                        };
                    }
                }
            }
            return null;
        }

        public async Task<List<OrderItem>> GetItemsForOrderAsync(int orderId)
        {
            const string sql = @"SELECT OrderItemId, OrderId, ProductId, Quantity, UnitPriceAtSale
                                  FROM OrderItems WHERE OrderId = @OrderId";
            var items = new List<OrderItem>();
            using (var conn = DatabaseHandler.Create())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@OrderId", orderId);
                await conn.OpenAsync();
                using (var reader = (MySqlDataReader) await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        items.Add(new OrderItem
                        {
                            OrderItemId = reader.GetInt32("OrderItemId"),
                            OrderId = reader.GetInt32("OrderId"),
                            ProductId = reader.GetInt32("ProductId"),
                            Quantity = reader.GetInt32("Quantity"),
                            UnitPriceAtSale = reader.GetDecimal("UnitPriceAtSale")
                        });
                    }
                }
            }
            return items;
        }

        public async Task<int> AddAsync(Order order)
        {
            const string sql = @"INSERT INTO Orders (CustomerId, TotalAmount, TotalDiscount, FinalAmount, OrderDate, OrderStatus)
                                  VALUES (@CustomerId, @TotalAmount, @TotalDiscount, @FinalAmount, @OrderDate, @OrderStatus);
                                  SELECT LAST_INSERT_ID();";
            using (var conn = DatabaseHandler.Create())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@CustomerId", order.CustomerId);
                cmd.Parameters.AddWithValue("@TotalAmount", order.TotalAmount);
                cmd.Parameters.AddWithValue("@TotalDiscount", order.TotalDiscount);
                cmd.Parameters.AddWithValue("@FinalAmount", order.FinalAmount);
                cmd.Parameters.AddWithValue("@OrderDate", order.OrderDate);
                cmd.Parameters.AddWithValue("@OrderStatus", (int)order.OrderStatus);
                await conn.OpenAsync();
                return System.Convert.ToInt32(await cmd.ExecuteScalarAsync());
            }
        }

        public async Task AddItemAsync(OrderItem item)
        {
            const string sql = @"INSERT INTO OrderItems (OrderId, ProductId, Quantity, UnitPriceAtSale)
                                  VALUES (@OrderId, @ProductId, @Quantity, @UnitPriceAtSale)";
            using (var conn = DatabaseHandler.Create())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@OrderId", item.OrderId);
                cmd.Parameters.AddWithValue("@ProductId", item.ProductId);
                cmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                cmd.Parameters.AddWithValue("@UnitPriceAtSale", item.UnitPriceAtSale);
                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }

        public async Task UpdateStatusAsync(int orderId, OrderStatus status)
        {
            const string sql = "UPDATE Orders SET OrderStatus = @OrderStatus WHERE OrderId = @OrderId";
            using (var conn = DatabaseHandler.Create())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@OrderStatus", (int)status);
                cmd.Parameters.AddWithValue("@OrderId", orderId);
                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }

        public async Task<decimal> GetSalesTotalAsync(DateTime from, DateTime to)
        {
            const string sql = @"SELECT COALESCE(SUM(FinalAmount), 0)
                                   FROM Orders
                                  WHERE OrderDate >= @From AND OrderDate < @To";
            using (var conn = DatabaseHandler.Create())
            using (var cmd  = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@From", from.Date);
                cmd.Parameters.AddWithValue("@To",   to.Date.AddDays(1));
                await conn.OpenAsync();
                return Convert.ToDecimal(await cmd.ExecuteScalarAsync());
            }
        }

        public async Task<decimal> GetCostOfGoodsSoldAsync(DateTime from, DateTime to)
        {
            const string sql = @"SELECT COALESCE(SUM(OI.Quantity * P.ProductCostPrice), 0)
                                   FROM OrderItems OI
                                   JOIN Orders O    ON O.OrderId    = OI.OrderId
                                   JOIN Products P  ON P.ProductId  = OI.ProductId
                                  WHERE O.OrderDate >= @From AND O.OrderDate < @To";
            using (var conn = DatabaseHandler.Create())
            using (var cmd  = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@From", from.Date);
                cmd.Parameters.AddWithValue("@To",   to.Date.AddDays(1));
                await conn.OpenAsync();
                return Convert.ToDecimal(await cmd.ExecuteScalarAsync());
            }
        }

        public async Task<int> GetOrderCountByDateAsync(DateTime date)
        {
            const string sql = @"SELECT COUNT(*) FROM Orders
                                  WHERE OrderDate >= @From AND OrderDate < @To";
            using (var conn = DatabaseHandler.Create())
            using (var cmd  = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@From", date.Date);
                cmd.Parameters.AddWithValue("@To",   date.Date.AddDays(1));
                await conn.OpenAsync();
                return Convert.ToInt32(await cmd.ExecuteScalarAsync());
            }
        }

        public async Task<List<Order>> GetUnpaidOrdersForCustomerAsync(int customerId)
        {
            const string sql = @"
                SELECT O.OrderId, O.CustomerId, O.TotalAmount, O.TotalDiscount,
                       O.FinalAmount, O.OrderDate, O.OrderStatus
                FROM   Orders O
                WHERE  O.CustomerId = @CustomerId
                  AND  O.FinalAmount >
                       (SELECT COALESCE(SUM(P.PaymentAmount), 0)
                        FROM   Payments P
                        WHERE  P.OrderId = O.OrderId)
                ORDER BY O.OrderDate DESC";

            var orders = new List<Order>();
            using (var conn = DatabaseHandler.Create())
            using (var cmd  = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@CustomerId", customerId);
                await conn.OpenAsync();
                using (var r = (MySqlDataReader)await cmd.ExecuteReaderAsync())
                {
                    while (await r.ReadAsync())
                    {
                        orders.Add(new Order
                        {
                            OrderId      = r.GetInt32("OrderId"),
                            CustomerId   = r.GetInt32("CustomerId"),
                            TotalAmount  = r.GetDecimal("TotalAmount"),
                            TotalDiscount= r.GetDecimal("TotalDiscount"),
                            FinalAmount  = r.GetDecimal("FinalAmount"),
                            OrderDate    = r.GetDateTime("OrderDate"),
                            OrderStatus  = (OrderStatus)r.GetInt32("OrderStatus")
                        });
                    }
                }
            }
            return orders;
        }

        public async Task<decimal> GetRemainingBalanceAsync(int orderId)
        {
            const string balanceSql = @"
                SELECT O.FinalAmount - COALESCE(SUM(P.PaymentAmount), 0)
                FROM   Orders O
                LEFT JOIN Payments P ON P.OrderId = O.OrderId
                WHERE  O.OrderId = @OrderId
                GROUP  BY O.FinalAmount";

            using (var conn = DatabaseHandler.Create())
            using (var cmd = new MySqlCommand(balanceSql, conn))
            {
                cmd.Parameters.AddWithValue("@OrderId", orderId);
                await conn.OpenAsync();
                var scalar = await cmd.ExecuteScalarAsync();
                return scalar == null ? 0m : Convert.ToDecimal(scalar);
            }
        }

        public async Task<decimal> GetTotalOutstandingAsync()
        {
            const string sql = @"
                SELECT COALESCE(SUM(O.FinalAmount), 0) - COALESCE(SUM(P.PaidAmount), 0)
                FROM   Orders O
                LEFT JOIN (SELECT OrderId, SUM(PaymentAmount) AS PaidAmount FROM Payments GROUP BY OrderId) P 
                       ON P.OrderId = O.OrderId";
            using (var conn = DatabaseHandler.Create())
            using (var cmd  = new MySqlCommand(sql, conn))
            {
                await conn.OpenAsync();
                var result = Convert.ToDecimal(await cmd.ExecuteScalarAsync());
                return result < 0 ? 0m : result;
            }
        }

        public async Task<List<OrderSummary>> GetAllOrderSummariesAsync()
        {
            const string sql = @"
                SELECT O.OrderId, COALESCE(C.CustomerName, 'Walk-in') AS CustomerName, 
                       O.FinalAmount, O.OrderDate, O.OrderStatus
                FROM Orders O
                LEFT JOIN Customers C ON C.CustomerId = O.CustomerId
                ORDER BY O.OrderDate DESC";

            var summaries = new List<OrderSummary>();
            using (var conn = DatabaseHandler.Create())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                await conn.OpenAsync();
                using (var r = (MySqlDataReader)await cmd.ExecuteReaderAsync())
                {
                    while (await r.ReadAsync())
                    {
                        summaries.Add(new OrderSummary
                        {
                            OrderId = r.GetInt32("OrderId"),
                            CustomerName = r.GetString("CustomerName"),
                            FinalAmount = r.GetDecimal("FinalAmount"),
                            OrderDate = r.GetDateTime("OrderDate"),
                            OrderStatus = (OrderStatus)r.GetInt32("OrderStatus")
                        });
                    }
                }
            }
            return summaries;
        }
    }
}
