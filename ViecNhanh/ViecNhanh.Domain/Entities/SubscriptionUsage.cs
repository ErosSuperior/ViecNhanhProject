using ViecNhanh.Domain.Common;

namespace ViecNhanh.Domain.Entities;

public class SubscriptionUsage : BaseEntity
{
    public long SubscriptionId { get; private set; }
    
    public DateTime PeriodStart { get; private set; }
    public DateTime PeriodEnd { get; private set; }
    
    public string UsageKey { get; private set; } = string.Empty;
    public int UsedCount { get; private set; }

    // Navigation
    public Subscription Subscription { get; private set; } = null!;

    private SubscriptionUsage() : base() { }

    public SubscriptionUsage(long subscriptionId, DateTime periodStart, DateTime periodEnd, string usageKey)
    {
        if (string.IsNullOrWhiteSpace(usageKey))
            throw new ArgumentException("Usage key is required", nameof(usageKey));

        SubscriptionId = subscriptionId;
        PeriodStart = periodStart;
        PeriodEnd = periodEnd;
        UsageKey = usageKey;
        UsedCount = 0;
    }

    public void Increment()
    {
        UsedCount++;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Reset()
    {
        UsedCount = 0;
        UpdatedAt = DateTime.UtcNow;
    }
}

