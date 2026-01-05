using ViecNhanh.Domain.Common;
using ViecNhanh.Domain.Enums;
using ViecNhanh.Domain.ValueObjects;

namespace ViecNhanh.Domain.Entities;

public class BillingOrder : BaseEntity, IAggregateRoot
{
    public long UserId { get; private set; }
    public long PlanId { get; private set; }
    public long? SubscriptionId { get; private set; }
    
    public Money Amount { get; private set; } = null!;
    public Money Discount { get; private set; } = null!;
    public Money FinalAmount { get; private set; } = null!;
    
    public OrderStatus Status { get; private set; } = OrderStatus.PENDING;
    public string OrderCode { get; private set; } = string.Empty;
    
    public long? CouponId { get; private set; }

    // Navigation
    public User User { get; private set; } = null!;
    public Plan Plan { get; private set; } = null!;
    public Subscription? Subscription { get; private set; }
    public Coupon? Coupon { get; private set; }
    public ICollection<BillingPayment> Payments { get; private set; } = new List<BillingPayment>();

    private BillingOrder() : base() { }

    public BillingOrder(long userId, long planId, Money amount, string orderCode, long? couponId = null)
    {
        if (string.IsNullOrWhiteSpace(orderCode))
            throw new ArgumentException("Order code is required", nameof(orderCode));

        UserId = userId;
        PlanId = planId;
        Amount = amount ?? throw new ArgumentNullException(nameof(amount));
        Discount = new Money(0, amount.Currency);
        FinalAmount = amount;
        OrderCode = orderCode;
        CouponId = couponId;
    }

    public void ApplyDiscount(Money discount)
    {
        Discount = discount ?? throw new ArgumentNullException(nameof(discount));
        FinalAmount = Amount.Subtract(discount);
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsPaid()
    {
        Status = OrderStatus.PAID;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Cancel()
    {
        Status = OrderStatus.CANCELED;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsFailed()
    {
        Status = OrderStatus.FAILED;
        UpdatedAt = DateTime.UtcNow;
    }
}

