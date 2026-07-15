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
    internal class EmployeeRepository: IEmployeeRepository
    {
       
 

       
            public async Task<Employee> GetByIdAsync(int employeeId)
            {
                const string sql = @"SELECT EmployeeId, EmployeeName, EmployeePhone, Salary, EmployeeHireDate, Position
                                  FROM Employees WHERE EmployeeId = @EmployeeId";
                using (var conn = DatabaseHandler.Create())
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@EmployeeId", employeeId);
                    await conn.OpenAsync();
                    using (var reader = (MySqlDataReader) await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync()) return Map(reader);
                    }
                }
                return null;
            }

            public async Task<List<Employee>> GetAllAsync()
            {
                const string sql = @"SELECT EmployeeId, EmployeeName, EmployeePhone, Salary, EmployeeHireDate, Position FROM Employees";
                var list = new List<Employee>();
                using (var conn = DatabaseHandler.Create())
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    await conn.OpenAsync();
                    using (var reader = (MySqlDataReader) await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync()) list.Add(Map(reader));
                    }
                }
                return list;
            }

            public async Task<int> AddAsync(Employee employee)
            {
                const string sql = @"INSERT INTO Employees (EmployeeName, EmployeePhone, Salary, EmployeeHireDate, Position)
                                  VALUES (@EmployeeName, @EmployeePhone, @Salary, @EmployeeHireDate, @Position);
                                  SELECT LAST_INSERT_ID();";
                using (var conn = DatabaseHandler.Create())
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    AddParams(cmd, employee);
                    await conn.OpenAsync();
                    return System.Convert.ToInt32(await cmd.ExecuteScalarAsync());
                }
            }

            public async Task UpdateAsync(Employee employee)
            {
                const string sql = @"UPDATE Employees SET EmployeeName = @EmployeeName, EmployeePhone = @EmployeePhone,
                                  Salary = @Salary, EmployeeHireDate = @EmployeeHireDate, Position = @Position
                                  WHERE EmployeeId = @EmployeeId";
                using (var conn = DatabaseHandler.Create())
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    AddParams(cmd, employee);
                    cmd.Parameters.AddWithValue("@EmployeeId", employee.EmployeeId);
                    await conn.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();
                }
            }

            public async Task DeleteAsync(int employeeId)
            {
                const string sql = "DELETE FROM Employees WHERE EmployeeId = @EmployeeId";
                using (var conn = DatabaseHandler.Create())
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@EmployeeId", employeeId);
                    await conn.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();
                }
            }

            private static void AddParams(MySqlCommand cmd, Employee e)
            {
                cmd.Parameters.AddWithValue("@EmployeeName", e.EmployeeName);
                cmd.Parameters.AddWithValue("@EmployeePhone", e.EmployeePhone);
                cmd.Parameters.AddWithValue("@Salary", e.EmployeeSalary);
                cmd.Parameters.AddWithValue("@EmployeeHireDate", e.EmployeeHireDate);
                cmd.Parameters.AddWithValue("@Position", e.EmployeePosition);
            }

            private static Employee Map(MySqlDataReader r) => new Employee
            {
                EmployeeId = r.GetInt32("EmployeeId"),
                EmployeeName = r.GetString("EmployeeName"),
                EmployeePhone = r.IsDBNull(r.GetOrdinal("EmployeePhone")) ? null : r.GetString("EmployeePhone"),
                EmployeeSalary = r.GetDecimal("EmployeeSalary"),
                EmployeeHireDate = r.GetDateTime("EmployeeHireDate"),
                EmployeePosition = r.IsDBNull(r.GetOrdinal("Position")) ? null : r.GetString("Position")
            };
        }
    }

