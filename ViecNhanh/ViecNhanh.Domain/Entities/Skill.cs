using ViecNhanh.Domain.Common;

namespace ViecNhanh.Domain.Entities;

public class Skill : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string? Category { get; private set; }
    public bool IsActive { get; private set; } = true;

    private Skill() : base() { }

    public Skill(string name, string? category = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Skill name is required", nameof(name));

        Name = name;
        Category = category;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }
}

