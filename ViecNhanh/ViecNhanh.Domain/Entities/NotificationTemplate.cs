using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ViecNhanh.Domain.Entities;

[Table("notification_templates")]
[Index("IsActive", "Type", Name = "idx_noti_template_active")]
[Index("TemplateKey", Name = "uq_noti_template_key", IsUnique = true)]
public partial class NotificationTemplate
{
    [Key]
    [Column("id")]
    public ulong Id { get; set; }

    [Column("template_key")]
    [StringLength(60)]
    public string TemplateKey { get; set; } = null!;

    [Column("title_template")]
    [StringLength(255)]
    public string TitleTemplate { get; set; } = null!;

    [Column("body_template", TypeName = "text")]
    public string BodyTemplate { get; set; } = null!;

    [Column("type")]
    [StringLength(50)]
    public string Type { get; set; } = null!;

    [Column("channels")]
    [StringLength(100)]
    public string Channels { get; set; } = null!;

    [Required]
    [Column("is_active")]
    public bool? IsActive { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at", TypeName = "datetime")]
    public DateTime UpdatedAt { get; set; }

    [InverseProperty("TemplateKeyNavigation")]
    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}
