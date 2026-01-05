using ViecNhanh.Domain.Common;
using ViecNhanh.Domain.Enums;

namespace ViecNhanh.Domain.Entities;

public class FeatureDefinition : BaseEntity
{
    public string FeatureKey { get; private set; } = string.Empty;
    public string FeatureName { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    
    public FeatureValueType ValueType { get; private set; }
    public string? DefaultValue { get; private set; }
    
    public bool IsActive { get; private set; } = true;

    // Navigation
    public ICollection<PlanFeature> PlanFeatures { get; private set; } = new List<PlanFeature>();

    private FeatureDefinition() : base() { }

    public FeatureDefinition(string featureKey, string featureName, FeatureValueType valueType, string? defaultValue = null)
    {
        if (string.IsNullOrWhiteSpace(featureKey))
            throw new ArgumentException("Feature key is required", nameof(featureKey));

        FeatureKey = featureKey;
        FeatureName = featureName;
        ValueType = valueType;
        DefaultValue = defaultValue;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }
}

