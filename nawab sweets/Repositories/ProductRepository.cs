using MySql.Data.MySqlClient;
using nawab_sweets.Data;
using nawab_sweets.Model_classes;
using nawab_sweets.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace nawab_sweets.Repositories
{
    internal class ProductRepository : IProductRepository
    {
        public async Task<Product> GetByIdAsync(int productId)
        {
            const string sql = @"SELECT ProductId, ProductName, ProductDescription, ProductPrice,
                                         ProductCostPrice, ProductStock, ProductCategory, ProductImage
                                  FROM Products WHERE ProductId = @ProductId";

            using (var conn = DatabaseHandler.Create())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ProductId", productId);
                await conn.OpenAsync();
                using (var reader = (MySqlDataReader)await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync()) return MapProduct(reader);
                }
            }
            return null;
        }

        public async Task<List<Product>> GetAllAsync()
        {
            const string sql = @"SELECT ProductId, ProductName, ProductDescription, ProductPrice,
                                         ProductCostPrice, ProductStock, ProductCategory, ProductImage
                                  FROM Products";
            var products = new List<Product>();
            using (var conn = DatabaseHandler.Create())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                await conn.OpenAsync();
                using (var reader = (MySqlDataReader)await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync()) products.Add(MapProduct(reader));
                }
            }
            return products;
        }

        public async Task<List<Product>> GetLowStockAsync(int threshold = 10)
        {
            const string sql = @"SELECT ProductId, ProductName, ProductDescription, ProductPrice,
                                         ProductCostPrice, ProductStock, ProductCategory, ProductImage
                                  FROM Products WHERE ProductStock <= @Threshold";
            var products = new List<Product>();
            using (var conn = DatabaseHandler.Create())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Threshold", threshold);
                await conn.OpenAsync();
                using (var reader = (MySqlDataReader)await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync()) products.Add(MapProduct(reader));
                }
            }
            return products;
        }

        public async Task<int> GetLowStockCountAsync(int threshold = 10)
        {
            const string sql = "SELECT COUNT(*) FROM Products WHERE ProductStock <= @Threshold";
            using (var conn = DatabaseHandler.Create())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Threshold", threshold);
                await conn.OpenAsync();
                return System.Convert.ToInt32(await cmd.ExecuteScalarAsync());
            }
        }

        public async Task<int> AddAsync(Product product)
        {
            const string sql = @"INSERT INTO Products
                                  (ProductName, ProductDescription, ProductPrice, ProductCostPrice, ProductStock, ProductCategory, ProductImage)
                                  VALUES (@ProductName, @ProductDescription, @ProductPrice, @ProductCostPrice, @ProductStock, @ProductCategory, @ProductImage);
                                  SELECT LAST_INSERT_ID();";
            using (var conn = DatabaseHandler.Create())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                AddProductParameters(cmd, product);
                await conn.OpenAsync();
                return System.Convert.ToInt32(await cmd.ExecuteScalarAsync());
            }
        }

        public async Task UpdateAsync(Product product)
        {
            const string sql = @"UPDATE Products SET
                                  ProductName = @ProductName,
                                  ProductDescription = @ProductDescription,
                                  ProductPrice = @ProductPrice,
                                  ProductCostPrice = @ProductCostPrice,
                                  ProductStock = @ProductStock,
                                  ProductCategory = @ProductCategory,
                                  ProductImage = @ProductImage
                                  WHERE ProductId = @ProductId";
            using (var conn = DatabaseHandler.Create())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                AddProductParameters(cmd, product);
                cmd.Parameters.AddWithValue("@ProductId", product.ProductId);
                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }

        public async Task DeleteAsync(int productId)
        {
            const string sql = "DELETE FROM Products WHERE ProductId = @ProductId";
            using (var conn = DatabaseHandler.Create())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ProductId", productId);
                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }

        private static void AddProductParameters(MySqlCommand cmd, Product product)
        {
            cmd.Parameters.AddWithValue("@ProductName", product.ProductName);
            cmd.Parameters.AddWithValue("@ProductDescription", product.ProductDescription ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@ProductPrice", product.ProductPrice);
            cmd.Parameters.AddWithValue("@ProductCostPrice", product.ProductCostPrice);
            cmd.Parameters.AddWithValue("@ProductStock", product.ProductStock);
            cmd.Parameters.AddWithValue("@ProductCategory", product.ProductCategory);
            cmd.Parameters.AddWithValue("@ProductImage", product.ProductImage ?? (object)DBNull.Value);
        }

        private static Product MapProduct(MySqlDataReader reader) => new Product
        {
            ProductId       = reader.GetInt32("ProductId"),
            ProductName     = reader.GetString("ProductName"),
            ProductDescription = reader.IsDBNull(reader.GetOrdinal("ProductDescription")) ? null : reader.GetString("ProductDescription"),
            ProductPrice    = reader.GetDecimal("ProductPrice"),
            ProductCostPrice = reader.GetDecimal("ProductCostPrice"),
            ProductStock    = reader.GetInt32("ProductStock"),
            ProductCategory = reader.GetString("ProductCategory"),
            ProductImage    = reader.IsDBNull(reader.GetOrdinal("ProductImage")) ? null : reader.GetString("ProductImage")
        };
    }
}
