using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ViecNhanh.Domain.Entities;

[Table("subscriptions")]
[Index("PlanId", Name = "idx_sub_plan")]
[Index("UserId", "Status", "EndAt", Name = "idx_sub_user_status")]
public partial class Subscription
{
    [Key]
    [Column("id")]
    public ulong Id { get; set; }

    [Column("user_id")]
    public ulong UserId { get; set; }

    [Column("plan_id")]
    public ulong PlanId { get; set; }

    [Column("status")]
    [StringLength(20)]
    public string Status { get; set; } = null!;

    [Column("start_at", TypeName = "datetime")]
    public DateTime StartAt { get; set; }

    [Column("end_at", TypeName = "datetime")]
    public DateTime EndAt { get; set; }

    [Column("auto_renew")]
    public bool AutoRenew { get; set; }

    [Column("cancelled_at", TypeName = "datetime")]
    public DateTime? CancelledAt { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at", TypeName = "datetime")]
    public DateTime UpdatedAt { get; set; }

    [InverseProperty("Subscription")]
    public virtual ICollection<BillingOrder> BillingOrders { get; set; } = new List<BillingOrder>();

    [ForeignKey("PlanId")]
    [InverseProperty("Subscriptions")]
    public virtual Plan Plan { get; set; } = null!;

    [InverseProperty("Subscription")]
    public virtual ICollection<SubscriptionUsage> SubscriptionUsages { get; set; } = new List<SubscriptionUsage>();

    [ForeignKey("UserId")]
    [InverseProperty("Subscriptions")]
    public virtual User User { get; set; } = null!;
}
