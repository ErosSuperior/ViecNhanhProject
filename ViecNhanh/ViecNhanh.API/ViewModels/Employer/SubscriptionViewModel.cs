namespace ViecNhanh.API.ViewModels.Employer
{
    public class SubscriptionViewModel
    {
        public List<PlanViewModel> Plans { get; set; } = new();
        public ulong? CurrentPlanId { get; set; }
        public DateTime? CurrentSubscriptionEndAt { get; set; }
        public List<string> FeatureKeys { get; set; } = new();
    }

    public class PlanViewModel
    {
        public ulong Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string BillingPeriod { get; set; } = string.Empty;
        public uint PeriodCount { get; set; }
        public decimal PriceVnd { get; set; }
        public string PriceDisplay => PriceVnd.ToString("N0") + " VND";
        public bool IsCurrentPlan { get; set; }
        public Dictionary<string, FeatureValueViewModel> Features { get; set; } = new();
    }

    public class FeatureValueViewModel
    {
        public string ValueType { get; set; } = string.Empty;
        public bool? ValueBool { get; set; }
        public int? ValueInt { get; set; }
        public string? ValueStr { get; set; }
        public string DisplayValue => ValueType switch
        {
            "BOOL" => ValueBool == true ? "Có" : "Không",
            "INT" => ValueInt?.ToString() ?? "0",
            "STR" => ValueStr ?? "",
            _ => ""
        };
    }

    public class CheckoutViewModel
    {
        public ulong PlanId { get; set; }
        public string PlanName { get; set; } = string.Empty;
        public decimal PriceVnd { get; set; }
        public string PriceDisplay => PriceVnd.ToString("N0") + " VND";
        public string? CouponCode { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal FinalAmount { get; set; }
        public string FinalAmountDisplay => FinalAmount.ToString("N0") + " VND";
        public string PaymentMethod { get; set; } = "VNPAY";
    }
}
