using MySql.Data.MySqlClient;
using nawab_sweets.Data;
using nawab_sweets.Model_classes;
using nawab_sweets.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace nawab_sweets.Repositories
{
    internal class ActivityLogRepository : IActivityLogRepository
    {
        public async Task AddAsync(ActivityLog log)
        {
            const string sql = @"
                INSERT INTO ActivityLogs (UserId, Username, Action, EntityType, EntityId, Description, LoggedAt)
                VALUES (@UserId, @Username, @Action, @EntityType, @EntityId, @Description, @LoggedAt)";

            using (var conn = DatabaseHandler.Create())
            using (var cmd  = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@UserId",      (object)log.UserId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Username",    log.Username ?? "System");
                cmd.Parameters.AddWithValue("@Action",      log.Action);
                cmd.Parameters.AddWithValue("@EntityType",  (object)log.EntityType ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@EntityId",    (object)log.EntityId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Description", log.Description);
                cmd.Parameters.AddWithValue("@LoggedAt",    log.LoggedAt == default ? DateTime.Now : log.LoggedAt);
                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }

        public async Task<List<ActivityLog>> GetRecentAsync(int count = 100)
        {
            string sql = $@"
                SELECT LogId, UserId, Username, Action, EntityType, EntityId, Description, LoggedAt
                FROM ActivityLogs
                ORDER BY LoggedAt DESC
                LIMIT {count}";

            var logs = new List<ActivityLog>();
            using (var conn = DatabaseHandler.Create())
            using (var cmd  = new MySqlCommand(sql, conn))
            {
                await conn.OpenAsync();
                using (var r = (MySqlDataReader)await cmd.ExecuteReaderAsync())
                {
                    while (await r.ReadAsync())
                    {
                        logs.Add(new ActivityLog
                        {
                            LogId       = r.GetInt32("LogId"),
                            UserId      = r.IsDBNull(r.GetOrdinal("UserId"))     ? (int?)null  : r.GetInt32("UserId"),
                            Username    = r.GetString("Username"),
                            Action      = r.GetString("Action"),
                            EntityType  = r.IsDBNull(r.GetOrdinal("EntityType")) ? null         : r.GetString("EntityType"),
                            EntityId    = r.IsDBNull(r.GetOrdinal("EntityId"))   ? (int?)null  : r.GetInt32("EntityId"),
                            Description = r.GetString("Description"),
                            LoggedAt    = r.GetDateTime("LoggedAt")
                        });
                    }
                }
            }
            return logs;
        }
    }
}
