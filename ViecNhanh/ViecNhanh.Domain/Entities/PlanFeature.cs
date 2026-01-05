using ViecNhanh.Domain.Common;
using ViecNhanh.Domain.Enums;

namespace ViecNhanh.Domain.Entities;

public class PlanFeature : BaseEntity
{
    public long PlanId { get; private set; }
    public string FeatureKey { get; private set; } = string.Empty;
    
    public FeatureValueType ValueType { get; private set; }
    public bool? ValueBool { get; private set; }
    public int? ValueInt { get; private set; }
    public string? ValueStr { get; private set; }

    // Navigation
    public Plan Plan { get; private set; } = null!;
    public FeatureDefinition FeatureDefinition { get; private set; } = null!;

    private PlanFeature() : base() { }

    public PlanFeature(long planId, string featureKey, FeatureValueType valueType)
    {
        PlanId = planId;
        FeatureKey = featureKey;
        ValueType = valueType;
    }

    public void SetValue(bool value)
    {
        if (ValueType != FeatureValueType.BOOL)
            throw new InvalidOperationException("Feature type is not BOOL");
        
        ValueBool = value;
    }

    public void SetValue(int value)
    {
        if (ValueType != FeatureValueType.INT)
            throw new InvalidOperationException("Feature type is not INT");
        
        ValueInt = value;
    }

    public void SetValue(string value)
    {
        if (ValueType != FeatureValueType.STRING)
            throw new InvalidOperationException("Feature type is not STRING");
        
        ValueStr = value;
    }

    public object? GetValue() => ValueType switch
    {
        FeatureValueType.BOOL => ValueBool,
        FeatureValueType.INT => ValueInt,
        FeatureValueType.STRING => ValueStr,
        _ => null
    };
}

