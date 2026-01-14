namespace ViecNhanh.API.ViewModels.Admin;

public class CouponsViewModel
{
    public List<CouponListItem> Coupons { get; set; } = new();
    public string? StatusFilter { get; set; }
}

public class CouponListItem
{
    public ulong Id { get; set; }
    public string Code { get; set; } = null!;
    public string DiscountType { get; set; } = null!;
    public decimal DiscountValue { get; set; }
    public uint? MaxRedemptions { get; set; }
    public uint RedeemedCount { get; set; }
    public DateTime? ValidFrom { get; set; }
    public DateTime? ValidTo { get; set; }
    public bool IsActive { get; set; }
    public bool IsExpired { get; set; }
    public decimal UsagePercent { get; set; }
}

public class CouponDetailViewModel
{
    public ulong? Id { get; set; }
    public string Code { get; set; } = null!;
    public string DiscountType { get; set; } = "PERCENT";
    public decimal DiscountValue { get; set; }
    public uint? MaxRedemptions { get; set; }
    public DateTime? ValidFrom { get; set; }
    public DateTime? ValidTo { get; set; }
    public bool IsActive { get; set; } = true;
    public uint RedeemedCount { get; set; }
}
