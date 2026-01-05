using ViecNhanh.Domain.Entities;
using ViecNhanh.Domain.Enums;

namespace ViecNhanh.Application.Interfaces.Repositories;

public interface ITrustScoreRepository : IRepository<TrustScoreCache>
{
    Task<TrustScoreCache?> GetByUserIdAsync(long userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<TrustScoreCache>> GetTopUsersAsync(UserRole role, int limit = 20, CancellationToken cancellationToken = default);
    Task<(int CompletedJobs, int CancelledJobs, int NoShowCount)> GetJobStatsAsync(long userId, CancellationToken cancellationToken = default);
}

