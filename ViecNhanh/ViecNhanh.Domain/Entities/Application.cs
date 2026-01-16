using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ViecNhanh.Domain.Entities;

[Table("applications")]
[Index("JobId", "Status", "AppliedAt", Name = "idx_app_job_status")]
[Index("SeekerId", "AppliedAt", Name = "idx_app_seeker")]
[Index("JobId", "SeekerId", Name = "uq_app_job_seeker", IsUnique = true)]
public partial class Application
{
    [Key]
    [Column("id")]
    public ulong Id { get; set; }

    [Column("job_id")]
    public ulong JobId { get; set; }

    [Column("seeker_id")]
    public ulong SeekerId { get; set; }

    [Column("status")]
    [StringLength(20)]
    public string Status { get; set; } = null!;

    [Column("applied_at", TypeName = "datetime")]
    public DateTime AppliedAt { get; set; }

    [Column("updated_at", TypeName = "datetime")]
    public DateTime UpdatedAt { get; set; }

    [Column("seeker_note")]
    [StringLength(500)]
    public string? SeekerNote { get; set; }

    [Column("employer_note")]
    [StringLength(500)]
    public string? EmployerNote { get; set; }

    [Column("accepted_at", TypeName = "datetime")]
    public DateTime? AcceptedAt { get; set; }

    [Column("rejected_at", TypeName = "datetime")]
    public DateTime? RejectedAt { get; set; }

    [Column("cancelled_at", TypeName = "datetime")]
    public DateTime? CancelledAt { get; set; }

    [Column("completed_at", TypeName = "datetime")]
    public DateTime? CompletedAt { get; set; }

    [Column("seeker_name_snapshot")]
    [StringLength(120)]
    public string? SeekerNameSnapshot { get; set; }

    [Column("seeker_phone_snapshot")]
    [StringLength(30)]
    public string? SeekerPhoneSnapshot { get; set; }

    [ForeignKey("JobId")]
    [InverseProperty("Applications")]
    public virtual Job Job { get; set; } = null!;

    [ForeignKey("SeekerId")]
    [InverseProperty("Applications")]
    public virtual User Seeker { get; set; } = null!;
}
