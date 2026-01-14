using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ViecNhanh.Application.Interfaces.Services;
using ViecNhanh.Infrastructure.Persistence;
using TrustScoreCache = ViecNhanh.Domain.Entities.TrustScoreCache;

namespace ViecNhanh.Infrastructure.Services
{
    public class TrustScoreService : ITrustScoreService
    {
        private readonly AppDbContext _context;

        public TrustScoreService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<double> CalculateTrustScoreAsync(ulong userId)
        {
            // Get user metrics
            var reviews = await _context.Reviews
                .Where(r => r.ToUserId == userId)
                .ToListAsync();

            var completedApplications = await _context.Applications
                .Where(a => a.SeekerId == userId && a.Status == "COMPLETED")
                .CountAsync();

            var noShowApplications = await _context.Applications
                .Where(a => a.SeekerId == userId && a.Status == "NO_SHOW")
                .CountAsync();

            var user = await _context.Users.FindAsync(userId);
            var accountTenureDays = user != null ? (DateTime.UtcNow - user.CreatedAt).TotalDays : 0;

            // Calculate metrics
            var averageRating = reviews.Any() ? reviews.Average(r => r.Rating) : 3.0;
            var totalJobs = completedApplications + noShowApplications;
            var completionRate = totalJobs > 0 ? (double)completedApplications / totalJobs : 0.5;
            var verifiedBonus = user?.VerifiedBadge == true ? 1.0 : 0.0;
            var tenureBonus = Math.Min(accountTenureDays / 365.0, 1.0); // Max 1.0 for 1 year+

            // Weighted calculation (0-100 scale)
            var score = (averageRating / 5.0 * 40.0) +  // 40% weight on rating (0-40 points)
                       (completionRate * 30.0) +         // 30% weight on completion rate (0-30 points)
                       (verifiedBonus * 20.0) +          // 20% weight on verification (0-20 points)
                       (tenureBonus * 10.0);             // 10% weight on tenure (0-10 points)

            // Apply penalties
            if (noShowApplications > 0)
            {
                score -= noShowApplications * 5; // -5 points per no-show
            }

            // Ensure score is within 0-100 range
            score = Math.Max(0, Math.Min(100, score));

            return score;
        }

        public async Task UpdateTrustScoreAsync(ulong userId)
        {
            var score = await CalculateTrustScoreAsync(userId);
            var level = await GetTrustLevelAsync(score);

            var reviews = await _context.Reviews
                .Where(r => r.ToUserId == userId)
                .ToListAsync();

            var completedJobs = await _context.Applications
                .CountAsync(a => a.SeekerId == userId && a.Status == "COMPLETED");

            var noShowCount = await _context.Applications
                .CountAsync(a => a.SeekerId == userId && a.Status == "NO_SHOW");

            var user = await _context.Users.FindAsync(userId);
            var userRole = user?.Role ?? "JOB_SEEKER";
            var hasVerifiedBadge = user?.VerifiedBadge ?? false;

            var trustCache = await _context.TrustScoreCaches.FindAsync(userId);

            if (trustCache == null)
            {
                trustCache = new TrustScoreCache
                {
                    UserId = userId,
                    Role = userRole,
                    TrustScore = (decimal)score,
                    TrustLevel = level,
                    TotalReviews = (uint)reviews.Count,
                    AverageRating = reviews.Any() ? (decimal)reviews.Average(r => r.Rating) : 0,
                    CompletedJobs = (uint)completedJobs,
                    CancelledJobs = 0,
                    NoShowCount = (uint)noShowCount,
                    HasVerifiedBadge = hasVerifiedBadge,
                    IsFlagged = false,
                    LastCalculatedAt = DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                _context.TrustScoreCaches.Add(trustCache);
            }
            else
            {
                trustCache.Role = userRole;
                trustCache.TrustScore = (decimal)score;
                trustCache.TrustLevel = level;
                trustCache.TotalReviews = (uint)reviews.Count;
                trustCache.AverageRating = reviews.Any() ? (decimal)reviews.Average(r => r.Rating) : 0;
                trustCache.CompletedJobs = (uint)completedJobs;
                trustCache.NoShowCount = (uint)noShowCount;
                trustCache.HasVerifiedBadge = hasVerifiedBadge;
                trustCache.LastCalculatedAt = DateTime.UtcNow;
                trustCache.UpdatedAt = DateTime.UtcNow;
                _context.TrustScoreCaches.Update(trustCache);
            }

            await _context.SaveChangesAsync();
        }

        public Task<string> GetTrustLevelAsync(double score)
        {
            string level = score switch
            {
                <= 40 => "LOW",
                <= 60 => "NEUTRAL",
                <= 80 => "GOOD",
                _ => "EXCELLENT"
            };
            
            return Task.FromResult(level);
        }

        public async Task RecalculateAllScoresAsync()
        {
            var userIds = await _context.Users
                .Where(u => u.Status == "ACTIVE")
                .Select(u => u.Id)
                .ToListAsync();

            foreach (var userId in userIds)
            {
                await UpdateTrustScoreAsync(userId);
            }
        }
    }
}
