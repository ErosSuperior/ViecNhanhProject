using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ViecNhanh.Domain.Entities;

[Table("feature_definitions")]
[Index("IsActive", Name = "idx_feature_active")]
[Index("FeatureKey", Name = "uq_feature_key", IsUnique = true)]
public partial class FeatureDefinition
{
    [Key]
    [Column("id")]
    public ulong Id { get; set; }

    [Column("feature_key")]
    [StringLength(60)]
    public string FeatureKey { get; set; } = null!;

    [Column("feature_name")]
    [StringLength(120)]
    public string FeatureName { get; set; } = null!;

    [Column("description")]
    [StringLength(500)]
    public string? Description { get; set; }

    [Column("value_type")]
    [StringLength(10)]
    public string ValueType { get; set; } = null!;

    [Column("default_value")]
    [StringLength(255)]
    public string? DefaultValue { get; set; }

    [Required]
    [Column("is_active")]
    public bool? IsActive { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at", TypeName = "datetime")]
    public DateTime UpdatedAt { get; set; }

    [InverseProperty("FeatureKeyNavigation")]
    public virtual ICollection<PlanFeature> PlanFeatures { get; set; } = new List<PlanFeature>();
}
