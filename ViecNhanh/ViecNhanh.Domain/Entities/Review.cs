using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ViecNhanh.Domain.Entities;

[Table("reviews")]
[Index("FromUserId", Name = "fk_reviews_from")]
[Index("JobId", Name = "idx_reviews_job")]
[Index("ToUserId", "CreatedAt", Name = "idx_reviews_to_user")]
[Index("JobId", "FromUserId", "ToUserId", Name = "uq_reviews_unique", IsUnique = true)]
public partial class Review
{
    [Key]
    [Column("id")]
    public ulong Id { get; set; }

    [Column("job_id")]
    public ulong JobId { get; set; }

    [Column("from_user_id")]
    public ulong FromUserId { get; set; }

    [Column("to_user_id")]
    public ulong ToUserId { get; set; }

    [Column("rating")]
    public byte Rating { get; set; }

    [Column("comment")]
    [StringLength(1000)]
    public string? Comment { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [ForeignKey("FromUserId")]
    [InverseProperty("ReviewFromUsers")]
    public virtual User FromUser { get; set; } = null!;

    [ForeignKey("JobId")]
    [InverseProperty("Reviews")]
    public virtual Job Job { get; set; } = null!;

    [ForeignKey("ToUserId")]
    [InverseProperty("ReviewToUsers")]
    public virtual User ToUser { get; set; } = null!;
}
