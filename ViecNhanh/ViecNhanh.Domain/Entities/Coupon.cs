using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ViecNhanh.Domain.Entities;

[Table("coupons")]
[Index("Code", Name = "uq_coupons_code", IsUnique = true)]
public partial class Coupon
{
    [Key]
    [Column("id")]
    public ulong Id { get; set; }

    [Column("code")]
    [StringLength(40)]
    public string Code { get; set; } = null!;

    [Column("discount_type")]
    [StringLength(10)]
    public string DiscountType { get; set; } = null!;

    [Column("discount_value")]
    [Precision(12, 2)]
    public decimal DiscountValue { get; set; }

    [Column("max_redemptions")]
    public uint? MaxRedemptions { get; set; }

    [Column("redeemed_count")]
    public uint RedeemedCount { get; set; }

    [Column("valid_from", TypeName = "datetime")]
    public DateTime? ValidFrom { get; set; }

    [Column("valid_to", TypeName = "datetime")]
    public DateTime? ValidTo { get; set; }

    [Required]
    [Column("is_active")]
    public bool? IsActive { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [InverseProperty("Coupon")]
    public virtual ICollection<BillingOrder> BillingOrders { get; set; } = new List<BillingOrder>();

    [InverseProperty("Coupon")]
    public virtual ICollection<CouponRedemption> CouponRedemptions { get; set; } = new List<CouponRedemption>();
}
