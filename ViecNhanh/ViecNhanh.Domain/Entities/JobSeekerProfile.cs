using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;

namespace ViecNhanh.Domain.Entities;

[Table("job_seeker_profiles")]
public partial class JobSeekerProfile
{
    [Key]
    [Column("user_id")]
    public ulong UserId { get; set; }

    [Column("bio", TypeName = "text")]
    public string? Bio { get; set; }

    [Column("education_summary")]
    [StringLength(255)]
    public string? EducationSummary { get; set; }

    [Column("preferred_radius_km")]
    public int PreferredRadiusKm { get; set; }

    [Required]
    [Column("is_available")]
    public bool? IsAvailable { get; set; }

    [Column("base_location")]
    public Point? BaseLocation { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at", TypeName = "datetime")]
    public DateTime UpdatedAt { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("JobSeekerProfile")]
    public virtual User User { get; set; } = null!;
}
