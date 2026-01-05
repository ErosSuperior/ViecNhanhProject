using ViecNhanh.Domain.Common;
using ViecNhanh.Domain.Enums;

namespace ViecNhanh.Domain.Entities;

public class Subscription : BaseEntity, IAggregateRoot
{
    public long UserId { get; private set; }
    public long PlanId { get; private set; }
    
    public SubscriptionStatus Status { get; private set; } = SubscriptionStatus.ACTIVE;
    public DateTime StartAt { get; private set; }
    public DateTime EndAt { get; private set; }
    
    public bool AutoRenew { get; private set; }
    public DateTime? CancelledAt { get; private set; }

    // Navigation
    public User User { get; private set; } = null!;
    public Plan Plan { get; private set; } = null!;
    public ICollection<SubscriptionUsage> Usages { get; private set; } = new List<SubscriptionUsage>();

    private Subscription() : base() { }

    public Subscription(long userId, long planId, DateTime startAt, DateTime endAt, bool autoRenew = false)
    {
        if (startAt >= endAt)
            throw new ArgumentException("Start date must be before end date");

        UserId = userId;
        PlanId = planId;
        StartAt = startAt;
        EndAt = endAt;
        AutoRenew = autoRenew;
        Status = SubscriptionStatus.ACTIVE;
    }

    public void Cancel()
    {
        Status = SubscriptionStatus.CANCELED;
        CancelledAt = DateTime.UtcNow;
        AutoRenew = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Expire()
    {
        Status = SubscriptionStatus.EXPIRED;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkPastDue()
    {
        Status = SubscriptionStatus.PAST_DUE;
        UpdatedAt = DateTime.UtcNow;
    }

    public bool IsActive() => Status == SubscriptionStatus.ACTIVE && DateTime.UtcNow < EndAt;
}

