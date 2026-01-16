using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ViecNhanh.Domain.Entities;

[Table("reports")]
[Index("ResolvedBy", Name = "fk_reports_resolver")]
[Index("ReporterId", "CreatedAt", Name = "idx_reports_reporter")]
[Index("Status", "CreatedAt", Name = "idx_reports_status_created")]
[Index("TargetType", "TargetId", Name = "idx_reports_target")]
public partial class Report
{
    [Key]
    [Column("id")]
    public ulong Id { get; set; }

    [Column("reporter_id")]
    public ulong ReporterId { get; set; }

    [Column("target_type")]
    [StringLength(20)]
    public string TargetType { get; set; } = null!;

    [Column("target_id")]
    public ulong TargetId { get; set; }

    [Column("category")]
    [StringLength(50)]
    public string Category { get; set; } = null!;

    [Column("description")]
    [StringLength(1000)]
    public string? Description { get; set; }

    [Column("status")]
    [StringLength(20)]
    public string Status { get; set; } = null!;

    [Column("created_at", TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [Column("resolved_at", TypeName = "datetime")]
    public DateTime? ResolvedAt { get; set; }

    [Column("resolved_by")]
    public ulong? ResolvedBy { get; set; }

    [Column("resolution_note")]
    [StringLength(500)]
    public string? ResolutionNote { get; set; }

    [InverseProperty("Report")]
    public virtual ICollection<ReportEvidence> ReportEvidences { get; set; } = new List<ReportEvidence>();

    [ForeignKey("ReporterId")]
    [InverseProperty("ReportReporters")]
    public virtual User Reporter { get; set; } = null!;

    [ForeignKey("ResolvedBy")]
    [InverseProperty("ReportResolvedByNavigations")]
    public virtual User? ResolvedByNavigation { get; set; }
}
