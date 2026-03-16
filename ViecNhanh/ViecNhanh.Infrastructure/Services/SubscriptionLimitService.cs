using Microsoft.EntityFrameworkCore;
using ViecNhanh.Application.Interfaces;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.Infrastructure.Services;

/// <summary>
/// Implements subscription feature limit checking and usage tracking
/// </summary>
public class SubscriptionLimitService : ISubscriptionLimitService
{
    private readonly AppDbContext _context;

    public SubscriptionLimitService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<FeatureUsageInfo> CanUseFeatureAsync(ulong userId, string featureKey)
    {
        return await GetFeatureUsageAsync(userId, featureKey);
    }

    public async Task<FeatureUsageInfo> GetFeatureUsageAsync(ulong userId, string featureKey)
    {
        // Get active subscription
        var subscription = await GetActiveSubscriptionAsync(userId);
        
        if (subscription == null)
        {
            return new FeatureUsageInfo
            {
                HasFeature = false,
                CanUse = false,
                Message = "Không có gói đăng ký hoạt động"
            };
        }

        // Get feature from plan
        var feature = await _context.PlanFeatures
            .FirstOrDefaultAsync(pf => pf.PlanId == subscription.PlanId && pf.FeatureKey == featureKey);

        if (feature == null)
        {
            return new FeatureUsageInfo
            {
                HasFeature = false,
                CanUse = false,
                Message = "Tính năng không có trong gói của bạn"
            };
        }

        int usage;
        string? message;
        
        // Special handling for MAX_ACTIVE_JOBS - count actual active jobs, not from usage table
        if (featureKey == "MAX_ACTIVE_JOBS")
        {
            // Count real active jobs from jobs table
            usage = await _context.Jobs
                .Where(j => j.EmployerId == userId && j.Status == "ACTIVE")
                .CountAsync();
            
            var limit = feature.ValueType == "INT" ? feature.ValueInt : null;
            var canUse = limit == null || usage < limit;
            message = canUse ? null : $"Bạn đã có {limit} việc đang hoạt động. Hãy đóng việc cũ để đăng việc mới.";
            
            return new FeatureUsageInfo
            {
                HasFeature = true,
                Limit = limit,
                CurrentUsage = usage,
                CanUse = canUse,
                Message = message
            };
        }
        
        // For other features (POST_JOBS_PER_MONTH, etc), use usage table
        var now = DateTime.UtcNow;
        var startOfMonth = DateOnly.FromDateTime(new DateTime(now.Year, now.Month, 1));
        var endOfMonth = startOfMonth.AddMonths(1);

        usage = await _context.SubscriptionUsages
            .Where(su => su.SubscriptionId == subscription.SubscriptionId 
                      && su.UsageKey == featureKey
                      && su.PeriodStart >= startOfMonth 
                      && su.PeriodStart < endOfMonth)
            .SumAsync(su => (int)su.UsedCount);

        // Get limit from feature (for INT type features)
        var limit2 = feature.ValueType == "INT" ? feature.ValueInt : null;
        var canUse2 = limit2 == null || usage < limit2;
        message = canUse2 ? null : $"Đã đạt giới hạn {limit2} cho tháng này";

        return new FeatureUsageInfo
        {
            HasFeature = true,
            Limit = limit2,
            CurrentUsage = usage,
            CanUse = canUse2,
            Message = message
        };
    }

    public async Task IncrementUsageAsync(ulong userId, string featureKey)
    {
        var subscription = await GetActiveSubscriptionAsync(userId);
        if (subscription == null)
            return;

        var now = DateTime.UtcNow;
        var periodStart = DateOnly.FromDateTime(new DateTime(now.Year, now.Month, 1));
        var periodEnd = periodStart.AddMonths(1).AddDays(-1);

        var existingUsage = await _context.SubscriptionUsages
            .FirstOrDefaultAsync(su => su.SubscriptionId == subscription.SubscriptionId
                                    && su.UsageKey == featureKey
                                    && su.PeriodStart == periodStart);

        if (existingUsage != null)
        {
            existingUsage.UsedCount++;
            existingUsage.UpdatedAt = now;
        }
        else
        {
            _context.SubscriptionUsages.Add(new Domain.Entities.SubscriptionUsage
            {
                SubscriptionId = subscription.SubscriptionId,
                UsageKey = featureKey,
                UsedCount = 1,
                PeriodStart = periodStart,
                PeriodEnd = periodEnd,
                CreatedAt = now,
                UpdatedAt = now
            });
        }

        await _context.SaveChangesAsync();
    }

    public async Task DecrementUsageAsync(ulong userId, string featureKey)
    {
        var subscription = await GetActiveSubscriptionAsync(userId);
        if (subscription == null)
            return;

        var now = DateTime.UtcNow;
        var periodStart = DateOnly.FromDateTime(new DateTime(now.Year, now.Month, 1));

        var existingUsage = await _context.SubscriptionUsages
            .FirstOrDefaultAsync(su => su.SubscriptionId == subscription.SubscriptionId
                                    && su.UsageKey == featureKey
                                    && su.PeriodStart == periodStart);

        if (existingUsage != null)
        {
            if (existingUsage.UsedCount > 1)
            {
                existingUsage.UsedCount--;
                existingUsage.UpdatedAt = now;
            }
            else
            {
                // If count would reach zero, remove the record to keep table clean
                _context.SubscriptionUsages.Remove(existingUsage);
            }

            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> HasFeatureAsync(ulong userId, string featureKey)
    {
        var subscription = await GetActiveSubscriptionAsync(userId);
        if (subscription == null)
            return false;

        return await _context.PlanFeatures
            .AnyAsync(pf => pf.PlanId == subscription.PlanId && pf.FeatureKey == featureKey);
    }

    public async Task<int?> GetFeatureValueAsync(ulong userId, string featureKey)
    {
        var subscription = await GetActiveSubscriptionAsync(userId);
        if (subscription == null)
            return null;

        var feature = await _context.PlanFeatures
            .FirstOrDefaultAsync(pf => pf.PlanId == subscription.PlanId && pf.FeatureKey == featureKey);

        return feature?.ValueType == "INT" ? feature.ValueInt : null;
    }

    public async Task<ActiveSubscriptionInfo?> GetActiveSubscriptionAsync(ulong userId)
    {
        var now = DateTime.Now;
        
        var subscription = await _context.Subscriptions
            .Include(s => s.Plan)
            .Where(s => s.UserId == userId 
                     && s.Status == "ACTIVE" 
                     && s.StartAt <= now 
                     && s.EndAt > now)
            .OrderByDescending(s => s.EndAt)
            .FirstOrDefaultAsync();

        if (subscription == null)
            return null;

        return new ActiveSubscriptionInfo
        {
            SubscriptionId = subscription.Id,
            PlanId = subscription.PlanId,
            PlanName = subscription.Plan.Name,
            StartDate = subscription.StartAt,
            EndDate = subscription.EndAt,
            Status = subscription.Status
        };
    }
}
