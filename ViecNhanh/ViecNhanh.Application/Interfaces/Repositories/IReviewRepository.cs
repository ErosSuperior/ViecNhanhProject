using ViecNhanh.Domain.Entities;

namespace ViecNhanh.Application.Interfaces.Repositories;

public interface IReviewRepository : IRepository<Review>
{
    Task<IEnumerable<Review>> GetReviewsForUserAsync(long userId, int page = 1, int pageSize = 10, CancellationToken cancellationToken = default);
    Task<(decimal? AverageRating, int TotalReviews)> GetUserRatingStatsAsync(long userId, CancellationToken cancellationToken = default);
    Task<bool> HasReviewedAsync(long jobId, long fromUserId, long toUserId, CancellationToken cancellationToken = default);
    Task<Review?> GetByJobAndUsersAsync(long jobId, long fromUserId, long toUserId, CancellationToken cancellationToken = default);
}

