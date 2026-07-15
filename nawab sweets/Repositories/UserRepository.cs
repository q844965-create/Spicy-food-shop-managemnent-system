using MySql.Data.MySqlClient;
using nawab_sweets.Model_classes;
using nawab_sweets.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nawab_sweets.Repositories.Interfaces;

namespace nawab_sweets.Repositories
{
  


    

        internal class UserRepository : IUserRepository
        {
            public async Task<User> GetByUsernameAsync(string username)
            {
                const string sql = @"SELECT UserId, Username, PasswordHash, Role FROM Users WHERE Username = @Username";
                using (var conn = DatabaseHandler.Create())
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    await conn.OpenAsync();
                    using (var reader = (MySqlDataReader) await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            return new User
                            {
                                UserId = reader.GetInt32("UserId"),
                                Username = reader.GetString("Username"),
                                PasswordHash = reader.GetString("PasswordHash"),
                                Role = (Role)reader.GetInt32("Role")
                            };
                        }
                    }
                }
                return null;
            }

            public async Task<int> AddAsync(User user)
            {
                const string sql = @"INSERT INTO Users (Username, PasswordHash, Role)
                                  VALUES (@Username, @PasswordHash, @Role);
                                  SELECT LAST_INSERT_ID();";
                using (var conn = DatabaseHandler.Create())
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", user.Username);
                    cmd.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
                    cmd.Parameters.AddWithValue("@Role", (int)user.Role);
                    await conn.OpenAsync();
                    return System.Convert.ToInt32(await cmd.ExecuteScalarAsync());
                }
            }
        }
    }
