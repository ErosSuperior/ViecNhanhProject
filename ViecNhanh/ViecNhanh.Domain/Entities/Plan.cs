using ViecNhanh.Domain.Common;
using ViecNhanh.Domain.Enums;
using ViecNhanh.Domain.ValueObjects;

namespace ViecNhanh.Domain.Entities;

public class Plan : BaseEntity
{
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    
    public UserRole TargetRole { get; private set; } = UserRole.EMPLOYER;
    public BillingPeriod BillingPeriod { get; private set; }
    public int PeriodCount { get; private set; } = 1;
    
    public Money Price { get; private set; } = null!;
    public bool IsActive { get; private set; } = true;

    // Navigation
    public ICollection<PlanFeature> Features { get; private set; } = new List<PlanFeature>();
    public ICollection<Subscription> Subscriptions { get; private set; } = new List<Subscription>();

    private Plan() : base() { }

    public Plan(string code, string name, UserRole targetRole, BillingPeriod billingPeriod, 
                int periodCount, Money price)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Code is required", nameof(code));
        
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required", nameof(name));

        Code = code;
        Name = name;
        TargetRole = targetRole;
        BillingPeriod = billingPeriod;
        PeriodCount = periodCount;
        Price = price ?? throw new ArgumentNullException(nameof(price));
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }
}

