using ViecNhanh.Domain.Common;

namespace ViecNhanh.Domain.Entities;

public class JobSeekerSkill : BaseEntity
{
    public long UserId { get; private set; }
    public long SkillId { get; private set; }
    public byte? Level { get; private set; } // 1-5

    // Navigation
    public User User { get; private set; } = null!;
    public Skill Skill { get; private set; } = null!;

    private JobSeekerSkill() : base() { }

    public JobSeekerSkill(long userId, long skillId, byte? level = null)
    {
        if (level.HasValue && (level.Value < 1 || level.Value > 5))
            throw new ArgumentException("Skill level must be between 1 and 5", nameof(level));

        UserId = userId;
        SkillId = skillId;
        Level = level;
    }

    public void SetLevel(byte level)
    {
        if (level < 1 || level > 5)
            throw new ArgumentException("Skill level must be between 1 and 5", nameof(level));
        
        Level = level;
        UpdatedAt = DateTime.UtcNow;
    }
}

