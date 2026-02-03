using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ViecNhanh.Domain.Entities
{
    public class Slidebar
    {
        public long Id { get; set; }
        public string Title { get; set; } = null!;

    [Column("image_url")]
    [StringLength(512)]
        public string ImageUrl { get; set; } = null!;

    [Column("link_url")]
    [StringLength(512)]
        public string? LinkUrl { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }

    [Column("start_time", TypeName = "datetime")]
        public DateTime? StartTime { get; set; }

    [Column("end_time", TypeName = "datetime")]
        public DateTime? EndTime { get; set; }

    [Column("created_at", TypeName = "datetime")]
        public DateTime CreatedAt { get; set; }

    [Column("updated_at", TypeName = "datetime")]
        public DateTime UpdatedAt { get; set; }
    }
}