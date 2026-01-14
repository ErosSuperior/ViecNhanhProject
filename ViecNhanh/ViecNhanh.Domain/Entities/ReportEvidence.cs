using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ViecNhanh.Domain.Entities;

[Table("report_evidence")]
[Index("ReportId", Name = "idx_report_evidence_report")]
public partial class ReportEvidence
{
    [Key]
    [Column("id")]
    public ulong Id { get; set; }

    [Column("report_id")]
    public ulong ReportId { get; set; }

    [Column("url")]
    [StringLength(800)]
    public string Url { get; set; } = null!;

    [Column("note")]
    [StringLength(255)]
    public string? Note { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [ForeignKey("ReportId")]
    [InverseProperty("ReportEvidences")]
    public virtual Report Report { get; set; } = null!;
}
