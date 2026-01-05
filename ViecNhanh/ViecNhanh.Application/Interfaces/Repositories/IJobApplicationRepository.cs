using ViecNhanh.Domain.Entities;
using ViecNhanh.Domain.Enums;

namespace ViecNhanh.Application.Interfaces.Repositories;

public interface IJobApplicationRepository : IRepository<JobApplication>
{
    Task<IEnumerable<JobApplication>> GetByJobIdAsync(long jobId, CancellationToken cancellationToken = default);
    Task<IEnumerable<JobApplication>> GetBySeekerIdAsync(long seekerId, CancellationToken cancellationToken = default);
    Task<bool> HasAlreadyAppliedAsync(long jobId, long seekerId, CancellationToken cancellationToken = default);
    Task<JobApplication?> GetWithDetailsAsync(long applicationId, CancellationToken cancellationToken = default);
    Task<IEnumerable<JobApplication>> GetByStatusAsync(ApplicationStatus status, CancellationToken cancellationToken = default);
    Task<int> CountByJobIdAsync(long jobId, CancellationToken cancellationToken = default);
}

