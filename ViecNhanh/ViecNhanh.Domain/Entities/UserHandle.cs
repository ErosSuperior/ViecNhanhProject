using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ViecNhanh.Domain.Entities;

[Table("user_handles")]
[Index("Handle", Name = "uq_user_handles_handle", IsUnique = true)]
public partial class UserHandle
{
    [Key]
    [Column("user_id")]
    public ulong UserId { get; set; }

    [Column("handle")]
    [StringLength(50)]
    public string Handle { get; set; } = null!;

    [Column("created_at", TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("UserHandle")]
    public virtual User User { get; set; } = null!;
}
