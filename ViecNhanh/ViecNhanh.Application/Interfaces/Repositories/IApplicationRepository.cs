using ViecNhanh.Domain.Entities;
using ViecNhanh.Domain.Enums;

namespace ViecNhanh.Application.Interfaces.Repositories;

public interface IApplicationRepository : IRepository<Application>
{
    Task<IEnumerable<Application>> GetByJobIdAsync(long jobId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Application>> GetBySeekerIdAsync(long seekerId, CancellationToken cancellationToken = default);
    Task<bool> HasAlreadyAppliedAsync(long jobId, long seekerId, CancellationToken cancellationToken = default);
    Task<Application?> GetWithDetailsAsync(long applicationId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Application>> GetByStatusAsync(ApplicationStatus status, CancellationToken cancellationToken = default);
    Task<int> CountByJobIdAsync(long jobId, CancellationToken cancellationToken = default);
}

