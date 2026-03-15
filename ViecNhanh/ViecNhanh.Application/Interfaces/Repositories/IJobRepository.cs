using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ViecNhanh.Application.Interfaces.Repositories
{
    public interface IJobRepository : IGenericRepository<Domain.Entities.Job>
    {
        // Location-based search
        Task<IEnumerable<Domain.Entities.Job>> SearchNearbyAsync(
            double latitude, 
            double longitude, 
            double radiusKm,
            ulong? categoryId = null,
            decimal? minSalary = null,
            decimal? maxSalary = null,
            bool? isFlashJob = null,
            bool? verifiedOnly = null,
            int page = 1,
            int pageSize = 20);
        
        Task<(IEnumerable<Domain.Entities.Job> Items, int TotalCount)> SearchNearbyWithCountAsync(
            double latitude,
            double longitude,
            double radiusKm,
            ulong? categoryId = null,
            decimal? minSalary = null,
            decimal? maxSalary = null,
            bool? isFlashJob = null,
            bool? verifiedOnly = null,
            int page = 1,
            int pageSize = 20);

        // Job management
        Task<Domain.Entities.Job?> GetWithDetailsAsync(ulong jobId);
        Task<IEnumerable<Domain.Entities.Job>> GetByEmployerAsync(ulong employerId);
        Task<IEnumerable<Domain.Entities.Job>> GetActiveJobsByEmployerAsync(ulong employerId);
        Task<IEnumerable<Domain.Entities.Job>> GetFlashJobsAsync();
        Task<IEnumerable<Domain.Entities.Job>> GetExpiringJobsAsync(DateTime beforeDate);
        
        // Statistics
        Task<int> GetActiveJobsCountAsync();
        Task<int> GetJobsCountByEmployerAsync(ulong employerId);
        Task<bool> HasReachedJobLimitAsync(ulong employerId, int limit);
        Task<List<ulong>> GetSeekerSkillIdsAsync(ulong seekerId);
    }
}
