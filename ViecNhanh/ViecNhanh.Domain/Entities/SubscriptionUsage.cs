using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ViecNhanh.Domain.Entities;

[Table("subscription_usages")]
[Index("SubscriptionId", "PeriodStart", Name = "idx_usage_sub_period")]
[Index("SubscriptionId", "PeriodStart", "UsageKey", Name = "uq_usage_period", IsUnique = true)]
public partial class SubscriptionUsage
{
    [Key]
    [Column("id")]
    public ulong Id { get; set; }

    [Column("subscription_id")]
    public ulong SubscriptionId { get; set; }

    [Column("period_start")]
    public DateOnly PeriodStart { get; set; }

    [Column("period_end")]
    public DateOnly PeriodEnd { get; set; }

    [Column("usage_key")]
    [StringLength(60)]
    public string UsageKey { get; set; } = null!;

    [Column("used_count")]
    public uint UsedCount { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at", TypeName = "datetime")]
    public DateTime UpdatedAt { get; set; }

    [ForeignKey("SubscriptionId")]
    [InverseProperty("SubscriptionUsages")]
    public virtual Subscription Subscription { get; set; } = null!;
}
