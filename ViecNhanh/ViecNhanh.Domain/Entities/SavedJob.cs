using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ViecNhanh.Domain.Entities;

[Table("saved_jobs")]
[Index("JobId", Name = "fk_saved_jobs_job")]
[Index("UserId", "CreatedAt", Name = "idx_saved_jobs_user")]
[Index("UserId", "JobId", Name = "uq_saved_jobs_user_job", IsUnique = true)]
public partial class SavedJob
{
    [Key]
    [Column("id")]
    public ulong Id { get; set; }

    [Column("user_id")]
    public ulong UserId { get; set; }

    [Column("job_id")]
    public ulong JobId { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [ForeignKey("JobId")]
    [InverseProperty("SavedJobs")]
    public virtual Job Job { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("SavedJobs")]
    public virtual User User { get; set; } = null!;
}
