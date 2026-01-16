using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ViecNhanh.Domain.Entities;

[Table("plan_features")]
[Index("FeatureKey", Name = "idx_plan_feature_key")]
[Index("PlanId", "FeatureKey", Name = "uq_plan_feature", IsUnique = true)]
public partial class PlanFeature
{
    [Key]
    [Column("id")]
    public ulong Id { get; set; }

    [Column("plan_id")]
    public ulong PlanId { get; set; }

    [Column("feature_key")]
    [StringLength(60)]
    public string FeatureKey { get; set; } = null!;

    [Column("value_type")]
    [StringLength(10)]
    public string ValueType { get; set; } = null!;

    [Column("value_bool")]
    public bool? ValueBool { get; set; }

    [Column("value_int")]
    public int? ValueInt { get; set; }

    [Column("value_str")]
    [StringLength(255)]
    public string? ValueStr { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [ForeignKey("FeatureKey")]
    [InverseProperty("PlanFeatures")]
    public virtual FeatureDefinition FeatureKeyNavigation { get; set; } = null!;

    [ForeignKey("PlanId")]
    [InverseProperty("PlanFeatures")]
    public virtual Plan Plan { get; set; } = null!;
}
