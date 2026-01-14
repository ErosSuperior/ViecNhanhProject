using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ViecNhanh.Application.Interfaces.Repositories;
using ViecNhanh.Infrastructure.Persistence;
using ReviewEntity = ViecNhanh.Domain.Entities.Review;

namespace ViecNhanh.Infrastructure.Repositories
{
    public class ReviewRepository : GenericRepository<ReviewEntity>, IReviewRepository
    {
        public ReviewRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<ReviewEntity>> GetByUserAsync(ulong userId)
        {
            return await _dbSet
                .Where(r => r.ToUserId == userId)
                .Include(r => r.FromUser)
                .Include(r => r.Job)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<ReviewEntity>> GetByJobAsync(ulong jobId)
        {
            return await _dbSet
                .Where(r => r.JobId == jobId)
                .Include(r => r.FromUser)
                .Include(r => r.ToUser)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<(double AverageRating, int TotalReviews)> GetUserRatingAsync(ulong userId)
        {
            var reviews = await _dbSet.Where(r => r.ToUserId == userId).ToListAsync();
            
            if (!reviews.Any())
            {
                return (0, 0);
            }

            var averageRating = reviews.Average(r => r.Rating);
            return (averageRating, reviews.Count);
        }

        public async Task<bool> HasReviewedAsync(ulong fromUserId, ulong toUserId, ulong jobId)
        {
            return await _dbSet.AnyAsync(r => r.FromUserId == fromUserId && r.ToUserId == toUserId && r.JobId == jobId);
        }

        public async Task<ReviewEntity?> GetReviewAsync(ulong fromUserId, ulong toUserId, ulong jobId)
        {
            return await _dbSet.FirstOrDefaultAsync(r => r.FromUserId == fromUserId && r.ToUserId == toUserId && r.JobId == jobId);
        }
    }
}
