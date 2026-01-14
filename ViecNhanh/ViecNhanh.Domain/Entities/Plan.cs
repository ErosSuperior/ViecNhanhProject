using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ViecNhanh.Domain.Entities;

[Table("plans")]
[Index("IsActive", Name = "idx_plans_active")]
[Index("Code", Name = "uq_plans_code", IsUnique = true)]
public partial class Plan
{
    [Key]
    [Column("id")]
    public ulong Id { get; set; }

    [Column("code")]
    [StringLength(40)]
    public string Code { get; set; } = null!;

    [Column("name")]
    [StringLength(120)]
    public string Name { get; set; } = null!;

    [Column("description")]
    [StringLength(500)]
    public string? Description { get; set; }

    [Column("target_role")]
    [StringLength(20)]
    public string TargetRole { get; set; } = null!;

    [Column("billing_period")]
    [StringLength(10)]
    public string BillingPeriod { get; set; } = null!;

    [Column("period_count")]
    public uint PeriodCount { get; set; }

    [Column("price_vnd")]
    [Precision(12, 2)]
    public decimal PriceVnd { get; set; }

    [Required]
    [Column("is_active")]
    public bool? IsActive { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at", TypeName = "datetime")]
    public DateTime UpdatedAt { get; set; }

    [InverseProperty("Plan")]
    public virtual ICollection<BillingOrder> BillingOrders { get; set; } = new List<BillingOrder>();

    [InverseProperty("Plan")]
    public virtual ICollection<PlanFeature> PlanFeatures { get; set; } = new List<PlanFeature>();

    [InverseProperty("Plan")]
    public virtual ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
}
