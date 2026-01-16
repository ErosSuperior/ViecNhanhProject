using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ViecNhanh.Domain.Entities;

[Table("job_media")]
[Index("JobId", Name = "idx_job_media_job")]
public partial class JobMedium
{
    [Key]
    [Column("id")]
    public ulong Id { get; set; }

    [Column("job_id")]
    public ulong JobId { get; set; }

    [Column("media_type")]
    [StringLength(20)]
    public string MediaType { get; set; } = null!;

    [Column("url")]
    [StringLength(800)]
    public string Url { get; set; } = null!;

    [Column("created_at", TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [ForeignKey("JobId")]
    [InverseProperty("JobMedia")]
    public virtual Job Job { get; set; } = null!;
}
