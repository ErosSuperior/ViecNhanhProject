using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;

namespace ViecNhanh.Domain.Entities;

[Table("jobs")]
[Index("CategoryId", Name = "idx_jobs_category")]
[Index("DeletedAt", Name = "idx_jobs_deleted")]
[Index("EmployerId", Name = "idx_jobs_employer")]
[Index("ModerationStatus", "IsScamSuspected", "CreatedAt", Name = "idx_jobs_moderation")]
[Index("Status", "IsFlashJob", "CreatedAt", Name = "idx_jobs_status_flash")]
[Index("EmployerVerified", Name = "idx_jobs_verified")]
public partial class Job
{
    [Key]
    [Column("id")]
    public ulong Id { get; set; }

    [Column("employer_id")]
    public ulong EmployerId { get; set; }

    [Column("category_id")]
    public ulong? CategoryId { get; set; }

    [Column("title")]
    [StringLength(180)]
    public string Title { get; set; } = null!;

    [Column("description", TypeName = "text")]
    public string Description { get; set; } = null!;

    [Column("positions_available")]
    public uint PositionsAvailable { get; set; }

    [Column("positions_filled")]
    public uint PositionsFilled { get; set; }

    [Column("job_type")]
    [StringLength(20)]
    public string JobType { get; set; } = null!;

    [Column("salary_min")]
    [Precision(12, 2)]
    public decimal? SalaryMin { get; set; }

    [Column("salary_max")]
    [Precision(12, 2)]
    public decimal? SalaryMax { get; set; }

    [Column("salary_unit")]
    [StringLength(10)]
    public string SalaryUnit { get; set; } = null!;

    [Column("shift_start", TypeName = "datetime")]
    public DateTime? ShiftStart { get; set; }

    [Column("shift_end", TypeName = "datetime")]
    public DateTime? ShiftEnd { get; set; }

    [Column("is_flash_job")]
    public bool IsFlashJob { get; set; }

    [Column("flash_deadline_at", TypeName = "datetime")]
    public DateTime? FlashDeadlineAt { get; set; }

    [Column("status")]
    [StringLength(20)]
    public string Status { get; set; } = null!;

    [Column("moderation_status")]
    [StringLength(20)]
    public string ModerationStatus { get; set; } = null!;

    [Column("is_scam_suspected")]
    public bool IsScamSuspected { get; set; }

    [Column("address_text")]
    [StringLength(255)]
    public string? AddressText { get; set; }

    [Column("location")]
    public Point Location { get; set; } = null!;

    [Column("employer_verified")]
    public bool EmployerVerified { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at", TypeName = "datetime")]
    public DateTime UpdatedAt { get; set; }

    [Column("expires_at", TypeName = "datetime")]
    public DateTime? ExpiresAt { get; set; }

    [Column("deleted_at", TypeName = "datetime")]
    public DateTime? DeletedAt { get; set; }

    [InverseProperty("Job")]
    public virtual ICollection<Application> Applications { get; set; } = new List<Application>();

    [ForeignKey("CategoryId")]
    [InverseProperty("Jobs")]
    public virtual JobCategory? Category { get; set; }

    [ForeignKey("EmployerId")]
    [InverseProperty("Jobs")]
    public virtual User Employer { get; set; } = null!;

    [InverseProperty("Job")]
    public virtual ICollection<JobMedium> JobMedia { get; set; } = new List<JobMedium>();

    [InverseProperty("Job")]
    public virtual ICollection<JobRequiredSkill> JobRequiredSkills { get; set; } = new List<JobRequiredSkill>();

    [InverseProperty("Job")]
    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    [InverseProperty("Job")]
    public virtual ICollection<SavedJob> SavedJobs { get; set; } = new List<SavedJob>();
}
