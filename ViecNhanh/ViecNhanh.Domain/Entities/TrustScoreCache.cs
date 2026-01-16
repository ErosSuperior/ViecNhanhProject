using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ViecNhanh.Domain.Entities;

[Table("trust_score_cache")]
[Index("TrustLevel", "TrustScore", Name = "idx_trust_level", IsDescending = new[] { false, true })]
[Index("Role", "TrustScore", Name = "idx_trust_role_score", IsDescending = new[] { false, true })]
public partial class TrustScoreCache
{
    [Key]
    [Column("user_id")]
    public ulong UserId { get; set; }

    [Column("role")]
    [StringLength(20)]
    public string Role { get; set; } = null!;

    [Column("total_reviews")]
    public uint TotalReviews { get; set; }

    [Column("average_rating")]
    [Precision(3, 2)]
    public decimal? AverageRating { get; set; }

    [Column("completed_jobs")]
    public uint CompletedJobs { get; set; }

    [Column("cancelled_jobs")]
    public uint CancelledJobs { get; set; }

    [Column("no_show_count")]
    public uint NoShowCount { get; set; }

    [Column("trust_score")]
    [Precision(5, 2)]
    public decimal TrustScore { get; set; }

    [Column("trust_level")]
    [StringLength(20)]
    public string TrustLevel { get; set; } = null!;

    [Column("has_verified_badge")]
    public bool HasVerifiedBadge { get; set; }

    [Column("is_flagged")]
    public bool IsFlagged { get; set; }

    [Column("last_calculated_at", TypeName = "datetime")]
    public DateTime LastCalculatedAt { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at", TypeName = "datetime")]
    public DateTime UpdatedAt { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("TrustScoreCache")]
    public virtual User User { get; set; } = null!;
}
