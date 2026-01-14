using System.Collections.Generic;
using System.Threading.Tasks;

namespace ViecNhanh.Application.Interfaces.Repositories
{
    public interface IReviewRepository : IGenericRepository<Domain.Entities.Review>
    {
        Task<IEnumerable<Domain.Entities.Review>> GetByUserAsync(ulong userId);
        Task<IEnumerable<Domain.Entities.Review>> GetByJobAsync(ulong jobId);
        Task<(double AverageRating, int TotalReviews)> GetUserRatingAsync(ulong userId);
        Task<bool> HasReviewedAsync(ulong fromUserId, ulong toUserId, ulong jobId);
        Task<Domain.Entities.Review?> GetReviewAsync(ulong fromUserId, ulong toUserId, ulong jobId);
    }
}
