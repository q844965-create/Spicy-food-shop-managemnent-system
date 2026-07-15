using MySql.Data.MySqlClient;
using nawab_sweets.Data;
using nawab_sweets.Model_classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nawab_sweets.Repositories.Interfaces;

namespace nawab_sweets.Repositories
{
   
        internal class SupplierRepository : ISupplierRepository
        {
            public async Task<Supplier> GetByIdAsync(int supplierId)
            {
                const string sql = @"SELECT SupplierId, SupplierName, SupplierPhone, SupplierAddress, SupplierStatus, SuppliedProducts, SupplierDescription
                                  FROM Suppliers WHERE SupplierId = @SupplierId";
                using (var conn = DatabaseHandler.Create())
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@SupplierId", supplierId);
                    await conn.OpenAsync();
                    using (var reader = (MySqlDataReader)await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync()) return Map(reader);
                    }
                }
                return null;
            }

            public async Task<List<Supplier>> GetAllAsync()
            {
                const string sql = @"SELECT SupplierId, SupplierName, SupplierPhone, SupplierAddress, SupplierStatus, SuppliedProducts, SupplierDescription FROM Suppliers";
                var list = new List<Supplier>();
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

            public async Task<int> AddAsync(Supplier supplier)
            {
                const string sql = @"INSERT INTO Suppliers (SupplierName, SupplierPhone, SupplierAddress, SupplierStatus, SuppliedProducts, SupplierDescription)
                                  VALUES (@SupplierName, @SupplierPhone, @SupplierAddress, @SupplierStatus, @SuppliedProducts, @SupplierDescription);
                                  SELECT LAST_INSERT_ID();";
                using (var conn = DatabaseHandler.Create())
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    AddParams(cmd, supplier);
                    await conn.OpenAsync();
                    return System.Convert.ToInt32(await cmd.ExecuteScalarAsync());
                }
            }

            public async Task UpdateAsync(Supplier supplier)
            {
                const string sql = @"UPDATE Suppliers SET SupplierName = @SupplierName, SupplierPhone = @SupplierPhone,
                                  SupplierAddress = @SupplierAddress, SupplierStatus = @SupplierStatus,
                                  SuppliedProducts = @SuppliedProducts, SupplierDescription = @SupplierDescription
                                  WHERE SupplierId = @SupplierId";
                using (var conn = DatabaseHandler.Create())
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    AddParams(cmd, supplier);
                    cmd.Parameters.AddWithValue("@SupplierId", supplier.SupplierId);
                    await conn.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();
                }
            }

            public async Task DeleteAsync(int supplierId)
            {
                const string sql = "DELETE FROM Suppliers WHERE SupplierId = @SupplierId";
                using (var conn = DatabaseHandler.Create())
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@SupplierId", supplierId);
                    await conn.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();
                }
            }

            private static void AddParams(MySqlCommand cmd, Supplier s)
            {
                cmd.Parameters.AddWithValue("@SupplierName", s.SupplierName);
                cmd.Parameters.AddWithValue("@SupplierPhone", s.SupplierPhone);
                cmd.Parameters.AddWithValue("@SupplierAddress", s.SupplierAddress);
                cmd.Parameters.AddWithValue("@SupplierStatus", s.SupplierStatus);
                cmd.Parameters.AddWithValue("@SuppliedProducts", s.SuppliedProducts ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@SupplierDescription", s.SupplierDescription ?? (object)DBNull.Value);
            }

            private static Supplier Map(MySqlDataReader r) => new Supplier(
                r.GetInt32("SupplierId"),
                r.GetString("SupplierName"),
                r.IsDBNull(r.GetOrdinal("SupplierPhone")) ? null : r.GetString("SupplierPhone"),
                r.IsDBNull(r.GetOrdinal("SupplierAddress")) ? null : r.GetString("SupplierAddress"),
                r.GetString("SupplierStatus"),
                r.IsDBNull(r.GetOrdinal("SuppliedProducts")) ? null : r.GetString("SuppliedProducts"),
                r.IsDBNull(r.GetOrdinal("SupplierDescription")) ? null : r.GetString("SupplierDescription")
            );
        }
    }
