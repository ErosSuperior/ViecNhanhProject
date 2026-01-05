using ViecNhanh.Domain.Common;

namespace ViecNhanh.Domain.Entities;

public class CouponRedemption : BaseEntity
{
    public long CouponId { get; private set; }
    public long UserId { get; private set; }
    public DateTime RedeemedAt { get; private set; } = DateTime.UtcNow;

    // Navigation
    public Coupon Coupon { get; private set; } = null!;
    public User User { get; private set; } = null!;

    private CouponRedemption() : base() { }

    public CouponRedemption(long couponId, long userId)
    {
        CouponId = couponId;
        UserId = userId;
        RedeemedAt = DateTime.UtcNow;
    }
}

