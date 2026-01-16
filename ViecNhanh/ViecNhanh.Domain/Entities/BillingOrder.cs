using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ViecNhanh.Domain.Entities;

[Table("billing_orders")]
[Index("CouponId", Name = "fk_order_coupon")]
[Index("PlanId", Name = "fk_order_plan")]
[Index("SubscriptionId", Name = "fk_order_sub")]
[Index("UserId", "Status", "CreatedAt", Name = "idx_orders_user_status")]
[Index("OrderCode", Name = "uq_orders_order_code", IsUnique = true)]
public partial class BillingOrder
{
    [Key]
    [Column("id")]
    public ulong Id { get; set; }

    [Column("user_id")]
    public ulong UserId { get; set; }

    [Column("plan_id")]
    public ulong PlanId { get; set; }

    [Column("subscription_id")]
    public ulong? SubscriptionId { get; set; }

    [Column("amount_vnd")]
    [Precision(12, 2)]
    public decimal AmountVnd { get; set; }

    [Column("discount_vnd")]
    [Precision(12, 2)]
    public decimal DiscountVnd { get; set; }

    [Column("final_amount_vnd")]
    [Precision(12, 2)]
    public decimal FinalAmountVnd { get; set; }

    [Column("currency")]
    [StringLength(5)]
    public string Currency { get; set; } = null!;

    [Column("status")]
    [StringLength(20)]
    public string Status { get; set; } = null!;

    [Column("order_code")]
    [StringLength(50)]
    public string OrderCode { get; set; } = null!;

    [Column("coupon_id")]
    public ulong? CouponId { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at", TypeName = "datetime")]
    public DateTime UpdatedAt { get; set; }

    [InverseProperty("Order")]
    public virtual ICollection<BillingPayment> BillingPayments { get; set; } = new List<BillingPayment>();

    [ForeignKey("CouponId")]
    [InverseProperty("BillingOrders")]
    public virtual Coupon? Coupon { get; set; }

    [ForeignKey("PlanId")]
    [InverseProperty("BillingOrders")]
    public virtual Plan Plan { get; set; } = null!;

    [ForeignKey("SubscriptionId")]
    [InverseProperty("BillingOrders")]
    public virtual Subscription? Subscription { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("BillingOrders")]
    public virtual User User { get; set; } = null!;
}
