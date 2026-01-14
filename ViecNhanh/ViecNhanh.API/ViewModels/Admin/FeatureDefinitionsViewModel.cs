namespace ViecNhanh.API.ViewModels.Admin;

public class FeatureDefinitionsViewModel
{
    public List<FeatureDefinitionListItem> Features { get; set; } = new();
}

public class FeatureDefinitionListItem
{
    public ulong Id { get; set; }
    public string FeatureKey { get; set; } = null!;
    public string FeatureName { get; set; } = null!;
    public string? Description { get; set; }
    public string ValueType { get; set; } = null!;
    public string? DefaultValue { get; set; }
    public bool IsActive { get; set; }
    public int UsageCount { get; set; }
}

public class FeatureDefinitionDetailViewModel
{
    public ulong? Id { get; set; }
    public string FeatureKey { get; set; } = null!;
    public string FeatureName { get; set; } = null!;
    public string? Description { get; set; }
    public string ValueType { get; set; } = "BOOL";
    public string? DefaultValue { get; set; }
    public bool IsActive { get; set; } = true;
}
