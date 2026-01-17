using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ViecNhanh.Domain.Entities;

[Table("notifications")]
[Index("TemplateKey", Name = "idx_noti_template")]
[Index("UserId", "IsRead", "CreatedAt", Name = "idx_noti_user_read")]
public partial class Notification
{
    [Key]
    [Column("id")]
    public ulong Id { get; set; }

    [Column("user_id")]
    public ulong UserId { get; set; }

    [Column("template_key")]
    [StringLength(60)]
    public string? TemplateKey { get; set; }

    [Column("type")]
    [StringLength(50)]
    public string Type { get; set; } = null!;

    [Column("title")]
    [StringLength(180)]
    public string Title { get; set; } = null!;

    [Column("body")]
    [StringLength(1000)]
    public string Body { get; set; } = null!;

    [Column("payload_json", TypeName = "text")]
    public string? PayloadJson { get; set; }

    [Column("is_read")]
    public bool IsRead { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [Column("read_at", TypeName = "datetime")]
    public DateTime? ReadAt { get; set; }

    [ForeignKey("TemplateKey")]
    [InverseProperty("Notifications")]
    public virtual NotificationTemplate? TemplateKeyNavigation { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("Notifications")]
    public virtual User User { get; set; } = null!;
}
