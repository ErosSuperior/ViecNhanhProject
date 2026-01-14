using System;
using System.Collections.Generic;

namespace ViecNhanh.API.ViewModels.Admin;

public class SubscriptionPlansViewModel
{
    public List<PlanListItem> Plans { get; set; } = new();
}

public class PlanListItem
{
    public ulong PlanId { get; set; }
    public string PlanCode { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public decimal PriceVnd { get; set; }
    public string BillingPeriod { get; set; } = null!;
    public int BillingPeriodCount { get; set; }
    public string TargetRole { get; set; } = null!;
    public bool IsActive { get; set; }
    public int SubscriberCount { get; set; }
    public int FeatureCount { get; set; }
}

public class PlanDetailViewModel
{
    public ulong? PlanId { get; set; }
    public string PlanCode { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public decimal PriceVnd { get; set; }
    public string BillingPeriod { get; set; } = "MONTH";
    public int BillingPeriodCount { get; set; } = 1;
    public string TargetRole { get; set; } = "EMPLOYER";
    public bool IsActive { get; set; } = true;
    public List<PlanFeatureItem> Features { get; set; } = new();
}

public class PlanFeatureItem
{
    public string FeatureKey { get; set; } = null!;
    public string FeatureName { get; set; } = null!;
    public string ValueType { get; set; } = null!;
    public bool? ValueBool { get; set; }
    public int? ValueInt { get; set; }
    public string? ValueStr { get; set; }
}
