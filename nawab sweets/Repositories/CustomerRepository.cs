using MySql.Data.MySqlClient;
using nawab_sweets.Model_classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nawab_sweets.Repositories.Interfaces;
using nawab_sweets.Data;
using System.Data.Common;

namespace nawab_sweets.Repositories
{
    internal class CustomerRepository:ICustomerRepository

    {


        public async Task<Customer> GetByIdAsync(int customerId)
        {
            const string sql = @"SELECT CustomerId, CustomerName, CustomerPhone, CustomerEmail, CustomerAddress
                                  FROM Customers WHERE CustomerId = @CustomerId";
            using (var conn = DatabaseHandler.Create())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@CustomerId", customerId);
                await conn.OpenAsync();
                using (var reader = (MySqlDataReader)await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync()) return Map(reader);
                }
            }
            return null;
        }

        public async Task<List<Customer>> GetAllAsync()
        {
            const string sql = @"SELECT CustomerId, CustomerName, CustomerPhone, CustomerEmail, CustomerAddress FROM Customers";
            var list = new List<Customer>();
            using (var conn = DatabaseHandler.Create())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                await conn.OpenAsync();
                using (var reader = (MySqlDataReader)await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync()) list.Add(Map(reader));
                }
            }
            return list;
        }

        public async Task<int> AddAsync(Customer customer)
        {
            const string sql = @"INSERT INTO Customers (CustomerName, CustomerPhone, CustomerEmail, CustomerAddress)
                                  VALUES (@CustomerName, @CustomerPhone, @CustomerEmail, @CustomerAddress);
                                  SELECT LAST_INSERT_ID();";
            using (var conn = DatabaseHandler.Create())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                AddParams(cmd, customer);
                await conn.OpenAsync();
                return System.Convert.ToInt32(await cmd.ExecuteScalarAsync());
            }
        }

        public async Task UpdateAsync(Customer customer)
        {
            const string sql = @"UPDATE Customers SET CustomerName = @CustomerName, CustomerPhone = @CustomerPhone,
                                  CustomerEmail = @CustomerEmail, CustomerAddress = @CustomerAddress
                                  WHERE CustomerId = @CustomerId";
            using (var conn = DatabaseHandler.Create())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                AddParams(cmd, customer);
                cmd.Parameters.AddWithValue("@CustomerId", customer.CustomerId);
                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }

        public async Task DeleteAsync(int customerId)
        {
            const string sql = "DELETE FROM Customers WHERE CustomerId = @CustomerId";
            using (var conn = DatabaseHandler.Create())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@CustomerId", customerId);
                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }

        public async Task<int> GetTotalCustomersAsync()
        {
            const string sql = "SELECT COUNT(*) FROM Customers";
            using (var conn = DatabaseHandler.Create())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                await conn.OpenAsync();
                return System.Convert.ToInt32(await cmd.ExecuteScalarAsync());
            }
        }

        public async Task<List<CustomerCredit>> GetOutstandingCreditsAsync()
        {
            const string sql = @"
                SELECT C.CustomerId, C.CustomerName,
                       COALESCE(SUM(O.FinalAmount), 0) - COALESCE(SUM(P.PaidAmount), 0) AS TotalOwed
                FROM   Customers C
                LEFT JOIN Orders O ON O.CustomerId = C.CustomerId
                LEFT JOIN (
                    SELECT OrderId, SUM(PaymentAmount) AS PaidAmount
                    FROM   Payments
                    GROUP  BY OrderId
                ) P ON P.OrderId = O.OrderId
                GROUP BY C.CustomerId, C.CustomerName
                HAVING TotalOwed > 0
                ORDER BY TotalOwed DESC";

            var result = new List<CustomerCredit>();
            using (var conn = DatabaseHandler.Create())
            using (var cmd  = new MySqlCommand(sql, conn))
            {
                await conn.OpenAsync();
                using (var r = (MySqlDataReader)await cmd.ExecuteReaderAsync())
                {
                    while (await r.ReadAsync())
                    {
                        result.Add(new CustomerCredit
                        {
                            CustomerId   = r.GetInt32("CustomerId"),
                            CustomerName = r.GetString("CustomerName"),
                            TotalOwed    = r.GetDecimal("TotalOwed")
                        });
                    }
                }
            }
            return result;
        }

        private static void AddParams(MySqlCommand cmd, Customer c)
        {
            cmd.Parameters.AddWithValue("@CustomerName", c.CustomerName);
            cmd.Parameters.AddWithValue("@CustomerPhone", c.CustomerPhone);
            cmd.Parameters.AddWithValue("@CustomerEmail", c.CustomerEmail);
            cmd.Parameters.AddWithValue("@CustomerAddress", c.CustomerAddress);
        }

        private static Customer Map(MySqlDataReader r) => new Customer
        {
            CustomerId = r.GetInt32("CustomerId"),
            CustomerName = r.GetString("CustomerName"),
            CustomerPhone = r.IsDBNull(r.GetOrdinal("CustomerPhone")) ? null : r.GetString("CustomerPhone"),
            CustomerEmail = r.IsDBNull(r.GetOrdinal("CustomerEmail")) ? null : r.GetString("CustomerEmail"),
            CustomerAddress = r.IsDBNull(r.GetOrdinal("CustomerAddress")) ? null : r.GetString("CustomerAddress")
        };
    }
    }
