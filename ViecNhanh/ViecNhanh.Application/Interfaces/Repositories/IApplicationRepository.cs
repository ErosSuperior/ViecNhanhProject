using System.Collections.Generic;
using System.Threading.Tasks;

namespace ViecNhanh.Application.Interfaces.Repositories
{
    public interface IJobApplicationRepository : IGenericRepository<Domain.Entities.Application>
    {
        Task<Domain.Entities.Application?> GetWithDetailsAsync(ulong applicationId);
        Task<IEnumerable<Domain.Entities.Application>> GetByJobAsync(ulong jobId);
        Task<IEnumerable<Domain.Entities.Application>> GetBySeekerAsync(ulong seekerId);
        Task<bool> HasAppliedAsync(ulong seekerId, ulong jobId);
        Task<int> GetPendingCountByJobAsync(ulong jobId);
        Task<int> GetAcceptedCountByJobAsync(ulong jobId);
        Task<IEnumerable<Domain.Entities.Application>> GetRecentApplicationsAsync(ulong seekerId, int count = 10);
    }
}
