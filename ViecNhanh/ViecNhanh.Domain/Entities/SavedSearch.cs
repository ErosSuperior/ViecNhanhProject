using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ViecNhanh.Domain.Entities;

[Table("saved_searches")]
[Index("CreatedAt", Name = "idx_saved_searches_created_at")]
[Index("UserId", Name = "idx_saved_searches_user_id")]
public partial class SavedSearch
{
    [Key]
    [Column("id")]
    public ulong Id { get; set; }

    [Column("user_id")]
    public ulong UserId { get; set; }

    [Column("name")]
    [StringLength(255)]
    public string Name { get; set; } = null!;

    [Column("search_criteria_json", TypeName = "json")]
    public string SearchCriteriaJson { get; set; } = null!;

    [Column("notification_enabled")]
    public bool NotificationEnabled { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at", TypeName = "datetime")]
    public DateTime? UpdatedAt { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("SavedSearches")]
    public virtual User User { get; set; } = null!;
}
