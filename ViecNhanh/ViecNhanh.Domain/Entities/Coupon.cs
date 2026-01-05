using ViecNhanh.Domain.Common;
using ViecNhanh.Domain.Enums;
using ViecNhanh.Domain.ValueObjects;

namespace ViecNhanh.Domain.Entities;

public class Coupon : BaseEntity
{
    public string Code { get; private set; } = string.Empty;
    
    public DiscountType DiscountType { get; private set; }
    public decimal DiscountValue { get; private set; }
    
    public int? MaxRedemptions { get; private set; }
    public int RedeemedCount { get; private set; }
    
    public DateTime? ValidFrom { get; private set; }
    public DateTime? ValidTo { get; private set; }
    public bool IsActive { get; private set; } = true;

    // Navigation
    public ICollection<CouponRedemption> Redemptions { get; private set; } = new List<CouponRedemption>();

    private Coupon() : base() { }

    public Coupon(string code, DiscountType discountType, decimal discountValue, 
                  int? maxRedemptions = null, DateTime? validFrom = null, DateTime? validTo = null)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Code is required", nameof(code));
        
        if (discountValue <= 0)
            throw new ArgumentException("Discount value must be positive", nameof(discountValue));

        Code = code.ToUpperInvariant();
        DiscountType = discountType;
        DiscountValue = discountValue;
        MaxRedemptions = maxRedemptions;
        ValidFrom = validFrom;
        ValidTo = validTo;
    }

    public bool IsValid()
    {
        if (!IsActive) return false;
        
        var now = DateTime.UtcNow;
        if (ValidFrom.HasValue && now < ValidFrom.Value) return false;
        if (ValidTo.HasValue && now > ValidTo.Value) return false;
        
        if (MaxRedemptions.HasValue && RedeemedCount >= MaxRedemptions.Value) return false;
        
        return true;
    }

    public void IncrementRedemption()
    {
        RedeemedCount++;
        UpdatedAt = DateTime.UtcNow;
    }

    public Money CalculateDiscount(Money originalAmount)
    {
        if (DiscountType == DiscountType.PERCENT)
        {
            return originalAmount.Multiply(DiscountValue / 100);
        }
        else
        {
            var discountMoney = new Money(DiscountValue, originalAmount.Currency);
            return originalAmount.IsGreaterThan(discountMoney) ? discountMoney : originalAmount;
        }
    }
}

