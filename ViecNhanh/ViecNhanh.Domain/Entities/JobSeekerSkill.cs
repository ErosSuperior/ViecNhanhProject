using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ViecNhanh.Domain.Entities;

[PrimaryKey("UserId", "SkillId")]
[Table("job_seeker_skills")]
[Index("SkillId", Name = "idx_js_skill_skill")]
public partial class JobSeekerSkill
{
    [Key]
    [Column("user_id")]
    public ulong UserId { get; set; }

    [Key]
    [Column("skill_id")]
    public ulong SkillId { get; set; }

    [Column("level")]
    public byte? Level { get; set; }

    [Column("created_at", TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [ForeignKey("SkillId")]
    [InverseProperty("JobSeekerSkills")]
    public virtual Skill Skill { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("JobSeekerSkills")]
    public virtual User User { get; set; } = null!;
}
