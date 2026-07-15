using nawab_sweets.Model_classes;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace nawab_sweets.Repositories.Interfaces
{
    internal interface IActivityLogRepository
    {
        Task AddAsync(ActivityLog log);
        Task<List<ActivityLog>> GetRecentAsync(int count = 100);
    }
}
