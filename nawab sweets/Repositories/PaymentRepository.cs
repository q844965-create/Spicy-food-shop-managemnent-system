using MySql.Data.MySqlClient;
using nawab_sweets.Model_classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nawab_sweets.Data;
using nawab_sweets.Repositories.Interfaces;

namespace nawab_sweets.Repositories
{
        internal class PaymentRepository : IPaymentRepository
        {
            public async Task<Payment> GetByOrderIdAsync(int orderId)
            {
                const string sql = @"SELECT PaymentId, OrderId, PaymentAmount, PaymentMethod, PaymentDate
                                  FROM Payments WHERE OrderId = @OrderId";
                using (var conn = DatabaseHandler.Create())
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@OrderId", orderId);
                    await conn.OpenAsync();
                    using (var reader = (MySqlDataReader) await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            return new Payment
                            {
                                PaymentId = reader.GetInt32("PaymentId"),
                                OrderId = reader.GetInt32("OrderId"),
                                PaymentAmount = reader.GetDecimal("PaymentAmount"),
                                PaymentMethod = (PaymentMethod)reader.GetInt32("PaymentMethod"),
                                PaymentDate = reader.GetDateTime("PaymentDate")
                            };
                        }
                    }
                }
                return null;
            }

            public async Task<int> AddAsync(Payment payment)
            {
                const string sql = @"INSERT INTO Payments (OrderId, PaymentAmount, PaymentMethod, PaymentDate)
                                  VALUES (@OrderId, @PaymentAmount, @PaymentMethod, @PaymentDate);
                                  SELECT LAST_INSERT_ID();";
                using (var conn = DatabaseHandler.Create())
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@OrderId", payment.OrderId);
                    cmd.Parameters.AddWithValue("@PaymentAmount", payment.PaymentAmount);
                    cmd.Parameters.AddWithValue("@PaymentMethod", (int)payment.PaymentMethod);
                    cmd.Parameters.AddWithValue("@PaymentDate", payment.PaymentDate);
                    await conn.OpenAsync();
                    return System.Convert.ToInt32(await cmd.ExecuteScalarAsync());
                }
            }

            public async Task<decimal> GetPaidAmountForOrderAsync(int orderId)
            {
                const string sql = @"SELECT COALESCE(SUM(PaymentAmount), 0) FROM Payments WHERE OrderId = @OrderId";
                using (var conn = DatabaseHandler.Create())
                using (var cmd  = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@OrderId", orderId);
                    await conn.OpenAsync();
                    return Convert.ToDecimal(await cmd.ExecuteScalarAsync());
                }
            }
        }
    }
