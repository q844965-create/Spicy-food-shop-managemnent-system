using MySql.Data.MySqlClient;
using nawab_sweets.Data;
using nawab_sweets.Model_classes;
using nawab_sweets.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace nawab_sweets.Repositories
{
    internal class ExpenseRepository : IExpenseRepository
    {
        public async Task<Expenses> GetByIdAsync(int expenseId)
        {
            const string sql = @"SELECT ExpenseId, ExpenseDescription, ExpenseAmount, ExpenseDate, ExpenseCategory
                                  FROM Expenses WHERE ExpenseId = @ExpenseId";
            using (var conn = DatabaseHandler.Create())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ExpenseId", expenseId);
                await conn.OpenAsync();
                using (var reader = (MySqlDataReader)await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync()) return Map(reader);
                }
            }
            return null;
        }

        public async Task<List<Expenses>> GetAllAsync()
        {
            const string sql = @"SELECT ExpenseId, ExpenseDescription, ExpenseAmount, ExpenseDate, ExpenseCategory FROM Expenses";
            var list = new List<Expenses>();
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

        public async Task<int> AddAsync(Expenses expense)
        {
            const string sql = @"INSERT INTO Expenses (ExpenseDescription, ExpenseAmount, ExpenseDate, ExpenseCategory)
                                  VALUES (@ExpenseDescription, @ExpenseAmount, @ExpenseDate, @ExpenseCategory);
                                  SELECT LAST_INSERT_ID();";
            using (var conn = DatabaseHandler.Create())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                AddParams(cmd, expense);
                await conn.OpenAsync();
                return System.Convert.ToInt32(await cmd.ExecuteScalarAsync());
            }
        }

        public async Task UpdateAsync(Expenses expense)
        {
            const string sql = @"UPDATE Expenses SET ExpenseDescription = @ExpenseDescription, ExpenseAmount = @ExpenseAmount,
                                  ExpenseDate = @ExpenseDate, ExpenseCategory = @ExpenseCategory
                                  WHERE ExpenseId = @ExpenseId";
            using (var conn = DatabaseHandler.Create())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                AddParams(cmd, expense);
                cmd.Parameters.AddWithValue("@ExpenseId", expense.ExpenseId);
                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }

        public async Task DeleteAsync(int expenseId)
        {
            const string sql = "DELETE FROM Expenses WHERE ExpenseId = @ExpenseId";
            using (var conn = DatabaseHandler.Create())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ExpenseId", expenseId);
                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }

        private static void AddParams(MySqlCommand cmd, Expenses e)
        {
            cmd.Parameters.AddWithValue("@ExpenseDescription", e.ExpenseDescription);
            cmd.Parameters.AddWithValue("@ExpenseAmount", e.ExpenseAmount);
            cmd.Parameters.AddWithValue("@ExpenseDate", e.ExpenseDate);
            cmd.Parameters.AddWithValue("@ExpenseCategory", e.ExpenseCategory);
        }

        private static Expenses Map(MySqlDataReader r) => new Expenses
        {
            ExpenseId = r.GetInt32("ExpenseId"),
            ExpenseDescription = r.IsDBNull(r.GetOrdinal("ExpenseDescription")) ? null : r.GetString("ExpenseDescription"),
            ExpenseAmount = r.GetDecimal("ExpenseAmount"),
            ExpenseDate = r.GetDateTime("ExpenseDate"),
            ExpenseCategory = r.IsDBNull(r.GetOrdinal("ExpenseCategory")) ? null : r.GetString("ExpenseCategory")
        };

        public async Task<decimal> GetExpensesTotalAsync(DateTime from, DateTime to)
        {
            const string sql = @"SELECT COALESCE(SUM(ExpenseAmount), 0)
                                    FROM Expenses
                                    WHERE ExpenseDate >= @From AND ExpenseDate < @To";
            using (var conn = DatabaseHandler.Create())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@From", from.Date);
                cmd.Parameters.AddWithValue("@To", to.Date.AddDays(1));
                await conn.OpenAsync();
                return Convert.ToDecimal(await cmd.ExecuteScalarAsync());
            }
        }
    }
}

