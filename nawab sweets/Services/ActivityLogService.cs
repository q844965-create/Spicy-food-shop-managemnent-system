using nawab_sweets.Model_classes;
using nawab_sweets.Repositories;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace nawab_sweets.Services
{
    public class ActivityLogService
    {
        private static readonly ActivityLogService _instance = new ActivityLogService();
        public static ActivityLogService Instance => _instance;

        private readonly ActivityLogRepository _repo = new ActivityLogRepository();

      
        public int?   CurrentUserId   { get; set; }
        public string CurrentUsername { get; set; } = "System";

        private ActivityLogService() { }

        public async Task LogAsync(string action, string description,
                                   string entityType = null, int? entityId = null)
        {
            try
            {
                await _repo.AddAsync(new ActivityLog
                {
                    UserId      = CurrentUserId,
                    Username    = CurrentUsername,
                    Action      = action,
                    EntityType  = entityType,
                    EntityId    = entityId,
                    Description = description,
                    LoggedAt    = DateTime.Now
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[ActivityLog error] " + ex.Message);
            }
        }

        public async Task<List<ActivityLog>> GetRecentAsync(int count = 100)
        {
            return await _repo.GetRecentAsync(count);
        }
    }
}
