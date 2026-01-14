using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ViecNhanh.Application.Interfaces.Repositories;
using ViecNhanh.Infrastructure.Persistence;
using SubscriptionEntity = ViecNhanh.Domain.Entities.Subscription;

namespace ViecNhanh.Infrastructure.Repositories
{
    public class SubscriptionRepository : GenericRepository<SubscriptionEntity>, ISubscriptionRepository
    {
        public SubscriptionRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<SubscriptionEntity?> GetActiveSubscriptionAsync(ulong userId)
        {
            return await _dbSet
                .Where(s => s.UserId == userId && s.Status == "ACTIVE" && s.EndAt > DateTime.UtcNow)
                .Include(s => s.Plan)
                    .ThenInclude(p => p.PlanFeatures)
                        .ThenInclude(pf => pf.FeatureKeyNavigation)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<SubscriptionEntity>> GetByUserAsync(ulong userId)
        {
            return await _dbSet
                .Where(s => s.UserId == userId)
                .Include(s => s.Plan)
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<SubscriptionEntity>> GetExpiringSubscriptionsAsync(DateTime beforeDate)
        {
            return await _dbSet
                .Where(s => s.Status == "ACTIVE" && s.EndAt <= beforeDate && s.EndAt > DateTime.UtcNow)
                .Include(s => s.User)
                .Include(s => s.Plan)
                .ToListAsync();
        }

        public async Task<bool> HasActiveSubscriptionAsync(ulong userId)
        {
            return await _dbSet.AnyAsync(s => s.UserId == userId && s.Status == "ACTIVE" && s.EndAt > DateTime.UtcNow);
        }

        public async Task<SubscriptionEntity?> GetWithUsageAsync(ulong subscriptionId)
        {
            return await _dbSet
                .Where(s => s.Id == subscriptionId)
                .Include(s => s.Plan)
                    .ThenInclude(p => p.PlanFeatures)
                .Include(s => s.SubscriptionUsages)
                .FirstOrDefaultAsync();
        }
    }
}
