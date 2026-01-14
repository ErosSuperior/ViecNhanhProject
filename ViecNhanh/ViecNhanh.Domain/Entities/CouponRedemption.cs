using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ViecNhanh.Domain.Entities;

[Table("coupon_redemptions")]
[Index("UserId", Name = "fk_coupon_red_user")]
[Index("CouponId", "UserId", Name = "uq_coupon_user", IsUnique = true)]
public partial class CouponRedemption
{
    [Key]
    [Column("id")]
    public ulong Id { get; set; }

    [Column("coupon_id")]
    public ulong CouponId { get; set; }

    [Column("user_id")]
    public ulong UserId { get; set; }

    [Column("redeemed_at", TypeName = "datetime")]
    public DateTime RedeemedAt { get; set; }

    [ForeignKey("CouponId")]
    [InverseProperty("CouponRedemptions")]
    public virtual Coupon Coupon { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("CouponRedemptions")]
    public virtual User User { get; set; } = null!;
}
