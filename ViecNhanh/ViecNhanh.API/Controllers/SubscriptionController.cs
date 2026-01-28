using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using ViecNhanh.API.ViewModels.Employer;
using ViecNhanh.Domain.Entities;
using ViecNhanh.Infrastructure.Persistence;
using ViecNhanh.Infrastructure.Services;

namespace ViecNhanh.API.Controllers
{
    [Authorize(Roles = "EMPLOYER")]
    public class SubscriptionController : Controller
    {
        private readonly AppDbContext _context;
        private readonly PaymentService _paymentService;

        public SubscriptionController(AppDbContext context, PaymentService paymentService)
        {
            _context = context;
            _paymentService = paymentService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            // Get current subscription
            var currentSubscription = await _context.Subscriptions
                .Where(s => s.UserId == userId && s.Status == "ACTIVE")
                .Include(s => s.Plan)
                .OrderByDescending(s => s.CreatedAt)
                .FirstOrDefaultAsync();

            // Get all active plans for EMPLOYER role
            var plans = await _context.Plans
                .Where(p => p.IsActive == true && p.TargetRole == "EMPLOYER")
                .Include(p => p.PlanFeatures)
                .ThenInclude(pf => pf.FeatureKeyNavigation)
                .OrderBy(p => p.PriceVnd)
                .ToListAsync();

            // Get all unique feature keys from plans
            var featureKeys = plans
                .SelectMany(p => p.PlanFeatures.Select(pf => pf.FeatureKey))
                .Distinct()
                .OrderBy(k => k)
                .ToList();

            var planViewModels = plans.Select(plan =>
            {
                var features = plan.PlanFeatures.ToDictionary(
                    pf => pf.FeatureKey,
                    pf => new FeatureValueViewModel
                    {
                        ValueType = pf.ValueType,
                        ValueBool = pf.ValueBool,
                        ValueInt = pf.ValueInt,
                        ValueStr = pf.ValueStr
                    }
                );

                return new PlanViewModel
                {
                    Id = plan.Id,
                    Code = plan.Code,
                    Name = plan.Name,
                    Description = plan.Description,
                    BillingPeriod = plan.BillingPeriod,
                    PeriodCount = plan.PeriodCount,
                    PriceVnd = plan.PriceVnd,
                    IsCurrentPlan = currentSubscription?.PlanId == plan.Id,
                    Features = features
                };
            }).ToList();

            var viewModel = new SubscriptionViewModel
            {
                Plans = planViewModels,
                CurrentPlanId = currentSubscription?.PlanId,
                CurrentSubscriptionEndAt = currentSubscription?.EndAt,
                FeatureKeys = featureKeys
            };

            if (featureKeys.Any())
            {
                var defs = await _context.FeatureDefinitions
                    .Where(fd => featureKeys.Contains(fd.FeatureKey))
                    .ToListAsync();

                foreach (var def in defs)
                {
                    viewModel.FeatureDefinitions[def.FeatureKey] = new FeatureDefinitionViewModel
                    {
                        FeatureKey = def.FeatureKey,
                        FeatureName = def.FeatureName,
                        Description = def.Description,
                        ValueType = def.ValueType,
                        DefaultValue = def.DefaultValue,
                        IsActive = def.IsActive ?? false
                    };
                }
            }

            // Populate CurrentUsage details and UsageItems if current subscription exists
            if (currentSubscription != null)
            {
                var subscription = currentSubscription;
                var plan = subscription.Plan;

                // Get plan features
                var planFeatures = await _context.PlanFeatures
                    .Where(pf => pf.PlanId == plan.Id)
                    .ToListAsync();

                // helpers
                int? GetFeatureLimitInt(string key)
                {
                    var feature = planFeatures.FirstOrDefault(pf => pf.FeatureKey == key);
                    if (feature == null) return null;
                    var vt = feature.ValueType?.ToUpperInvariant() ?? string.Empty;
                    if (vt.Contains("INT")) return feature.ValueInt;
                    if (vt.Contains("BOOL")) return feature.ValueBool == true ? 1 : 0;
                    if (vt.Contains("STR") || vt.Contains("STRING"))
                    {
                        if (int.TryParse(feature.ValueStr, out var parsed)) return parsed;
                        return null;
                    }
                    return null;
                }

                bool GetFeatureBool(string key)
                {
                    var feature = planFeatures.FirstOrDefault(pf => pf.FeatureKey == key);
                    if (feature == null) return false;
                    var vt = feature.ValueType?.ToUpperInvariant() ?? string.Empty;
                    if (vt.Contains("BOOL")) return feature.ValueBool == true;
                    if (vt.Contains("INT")) return (feature.ValueInt ?? 0) > 0;
                    if (!string.IsNullOrEmpty(feature.ValueStr))
                    {
                        return bool.TryParse(feature.ValueStr, out var b) && b;
                    }
                    return false;
                }

                int? jobPostsLimit = GetFeatureLimitInt("POST_JOBS_PER_MONTH");
                int? flashJobsLimit = GetFeatureLimitInt("FLASH_JOBS_PER_MONTH");
                int? featuredJobsLimit = GetFeatureLimitInt("FEATURED_BADGE"); // if you store as INT cap; else use boolean
                int? applicationsLimit = GetFeatureLimitInt("APPLICATIONS"); // if you have such key, else null
                int? maxActiveJobs = GetFeatureLimitInt("MAX_ACTIVE_JOBS");
                int? boostCountPerMonth = GetFeatureLimitInt("BOOST_COUNT_PER_MONTH");

                var jobPostsUsed = await _context.Jobs
                    .Where(j => j.EmployerId == userId &&
                               j.CreatedAt >= subscription.StartAt &&
                               j.CreatedAt <= subscription.EndAt)
                    .CountAsync();

                var flashJobsUsed = await _context.Jobs
                    .Where(j => j.EmployerId == userId &&
                               j.IsFlashJob &&
                               j.CreatedAt >= subscription.StartAt &&
                               j.CreatedAt <= subscription.EndAt)
                    .CountAsync();

                // featured jobs: if your Job entity has an IsFeatured flag, count it; otherwise leave 0
                int featuredJobsUsed = 0;
                try
                {
                    featuredJobsUsed = await _context.Jobs
                        .Where(j => j.EmployerId == userId &&
                                   EF.Property<bool?>(j, "IsFeatured") == true &&
                                   j.CreatedAt >= subscription.StartAt &&
                                   j.CreatedAt <= subscription.EndAt)
                        .CountAsync();
                }
                catch
                {
                    // no IsFeatured column / property — keep 0
                }

                var applicationsReceived = await _context.Applications
                    .Where(a => a.Job.EmployerId == userId &&
                               a.AppliedAt >= subscription.StartAt &&
                               a.AppliedAt <= subscription.EndAt)
                    .CountAsync();

                var activeJobs = await _context.Jobs
                    .Where(j => j.EmployerId == userId && j.Status == "OPEN")
                    .CountAsync();

                var daysRemaining = (int)(subscription.EndAt - DateTime.UtcNow).TotalDays;

                var currentUsage = new CurrentUsageViewModel
                {
                    SubscriptionId = subscription.Id,
                    PlanName = plan.Name,
                    PlanType = plan.Name,
                    StartDate = subscription.StartAt,
                    EndDate = subscription.EndAt,
                    IsActive = subscription.Status == "ACTIVE",
                    DaysRemaining = daysRemaining > 0 ? daysRemaining : 0,

                    JobPostsLimit = jobPostsLimit,
                    JobPostsUsed = jobPostsUsed,

                    FlashJobsLimit = flashJobsLimit,
                    FlashJobsUsed = flashJobsUsed,

                    FeaturedJobsLimit = featuredJobsLimit,
                    FeaturedJobsUsed = featuredJobsUsed,

                    ApplicationsLimit = applicationsLimit,
                    ApplicationsReceived = applicationsReceived,

                    MaxActiveJobs = maxActiveJobs,
                    BoostCountPerMonth = boostCountPerMonth,

                    PriorityListing = GetFeatureBool("PRIORITY_LISTING"),
                    FeaturedBadge = GetFeatureBool("FEATURED_BADGE"),
                    BoostAvailable = GetFeatureBool("BOOST_AVAILABLE"),
                    AdvancedAnalytics = GetFeatureBool("ADVANCED_ANALYTICS"),
                    ExportData = GetFeatureBool("EXPORT_DATA"),
                    CandidateSearch = GetFeatureBool("CANDIDATE_SEARCH"),
                    CustomBranding = GetFeatureBool("CUSTOM_BRANDING"),
                    CompanyPage = GetFeatureBool("COMPANY_PAGE"),
                    PrioritySupport = GetFeatureBool("PRIORITY_SUPPORT"),
                    DedicatedAccountManager = GetFeatureBool("DEDICATED_ACCOUNT_MANAGER"),
                    AutoApply = GetFeatureBool("AUTO_APPLY"),
                    PriorityApplication = GetFeatureBool("PRIORITY_APPLICATION"),
                    HideProfileAds = GetFeatureBool("HIDE_PROFILE_ADS"),

                    ActiveJobs = activeJobs
                };

                viewModel.CurrentUsage = currentUsage;

                // Populate UsageItems from subscription_usages table for the current month (only used features)
                var now = DateTime.UtcNow;
                var periodStart = DateOnly.FromDateTime(new DateTime(now.Year, now.Month, 1));

                var usages = await _context.SubscriptionUsages
                    .Where(su => su.SubscriptionId == subscription.Id && su.PeriodStart == periodStart && su.UsedCount > 0)
                    .ToListAsync();

                foreach (var su in usages)
                {
                    var key = su.UsageKey;
                    var name = viewModel.FeatureDefinitions.ContainsKey(key) ? viewModel.FeatureDefinitions[key].FeatureName : key;
                    int? limit = GetFeatureLimitInt(key);
                    string unit = key switch
                    {
                        "POST_JOBS_PER_MONTH" => "tin",
                        "FLASH_JOBS_PER_MONTH" => "tin",
                        "FEATURED_BADGE" => "tin",
                        "APPLICATIONS" => "lượt",
                        "MAX_ACTIVE_JOBS" => "việc",
                        _ => string.Empty
                    };

                    viewModel.UsageItems.Add(new UsageItemViewModel
                    {
                        FeatureKey = key,
                        FeatureName = name,
                        Used = (int)su.UsedCount,
                        Limit = limit,
                        Unit = unit
                    });
                }
            }

            return View("~/Views/Employer/MySubscription.cshtml", viewModel);
        }

        [HttpGet("Checkout/{planId}")]
        public async Task<IActionResult> Checkout(ulong planId)
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var plan = await _context.Plans
                .FirstOrDefaultAsync(p => p.Id == planId && p.IsActive == true && p.TargetRole == "EMPLOYER");

            if (plan == null)
                return NotFound();

            var viewModel = new CheckoutViewModel
            {
                PlanId = plan.Id,
                PlanName = plan.Name,
                PriceVnd = plan.PriceVnd,
                FinalAmount = plan.PriceVnd
            };

            return View("~/Views/Employer/Checkout.cshtml", viewModel);
        }

        [HttpPost("ApplyCoupon")]
        public async Task<IActionResult> ApplyCoupon([FromBody] ApplyCouponRequest request)
        {
            var coupon = await _context.Coupons
                .FirstOrDefaultAsync(c => c.Code == request.CouponCode && 
                                         c.IsActive == true &&
                                         (!c.ValidFrom.HasValue || c.ValidFrom <= DateTime.UtcNow) &&
                                         (!c.ValidTo.HasValue || c.ValidTo >= DateTime.UtcNow));

            if (coupon == null)
            {
                return Json(new { success = false, message = "Mã giảm giá không hợp lệ hoặc đã hết hạn" });
            }

            // Check usage limit
            var usageCount = await _context.BillingOrders
                .CountAsync(bo => bo.CouponId == coupon.Id && bo.Status == "COMPLETED");

            if (coupon.MaxRedemptions.HasValue && usageCount >= coupon.MaxRedemptions.Value)
            {
                return Json(new { success = false, message = "Mã giảm giá đã hết lượt sử dụng" });
            }

            var plan = await _context.Plans.FindAsync(request.PlanId);
            if (plan == null)
                return Json(new { success = false, message = "Gói đăng ký không tồn tại" });

            decimal discountAmount = 0;
            if (coupon.DiscountType == "PERCENTAGE")
            {
                discountAmount = plan.PriceVnd * (coupon.DiscountValue / 100);
            }
            else if (coupon.DiscountType == "FIXED")
            {
                discountAmount = coupon.DiscountValue;
            }

            var finalAmount = Math.Max(0, plan.PriceVnd - discountAmount);

            return Json(new
            {
                success = true,
                discountAmount = discountAmount,
                finalAmount = finalAmount,
                couponName = coupon.Code
            });
        }

        [HttpPost("CreateOrder")]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var plan = await _context.Plans
                .FirstOrDefaultAsync(p => p.Id == request.PlanId && p.IsActive == true);

            if (plan == null)
                return Json(new { success = false, message = "Gói đăng ký không tồn tại" });

            // Calculate final amount
            decimal finalAmount = plan.PriceVnd;
            string? couponCode = null;

            if (!string.IsNullOrEmpty(request.CouponCode))
            {
                var coupon = await _context.Coupons
                    .FirstOrDefaultAsync(c => c.Code == request.CouponCode && c.IsActive == true);
                
                if (coupon != null)
                {
                    decimal discount = 0;
                    if (coupon.DiscountType == "PERCENTAGE")
                    {
                        discount = plan.PriceVnd * (coupon.DiscountValue / 100);
                    }
                    else if (coupon.DiscountType == "FIXED")
                    {
                        discount = coupon.DiscountValue;
                    }
                    finalAmount = Math.Max(0, plan.PriceVnd - discount);
                    couponCode = coupon.Code;
                }
            }

            // Generate order code
            var orderCode = $"ORD{DateTime.UtcNow:yyyyMMddHHmmss}{userId}";

            // Create billing order
            var order = new BillingOrder
            {
                UserId = userId,
                PlanId = plan.Id,
                AmountVnd = plan.PriceVnd,
                DiscountVnd = plan.PriceVnd - finalAmount,
                FinalAmountVnd = finalAmount,
                Currency = "VND",
                OrderCode = orderCode,
                CouponId = !string.IsNullOrEmpty(couponCode) ? await _context.Coupons.Where(c => c.Code == couponCode).Select(c => c.Id).FirstOrDefaultAsync() : null,
                Status = "PENDING",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.BillingOrders.Add(order);
            await _context.SaveChangesAsync();

            // TODO: Generate payment URL (VNPay/Momo) and return
            // For now, return order ID
            return Json(new
            {
                success = true,
                orderId = order.Id,
                paymentUrl = $"/Subscription/Payment/{order.Id}" // Placeholder
            });
        }

        [HttpGet("Usage")]
        public async Task<IActionResult> Usage()
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            // Get current active subscription
            var subscription = await _context.Subscriptions
                .Where(s => s.UserId == userId && s.Status == "ACTIVE")
                .Include(s => s.Plan)
                .OrderByDescending(s => s.CreatedAt)
                .FirstOrDefaultAsync();

            var usageModel = new CurrentUsageViewModel();

            if (subscription != null)
            {
                var plan = subscription.Plan;

                var planFeatures = await _context.PlanFeatures
                    .Where(pf => pf.PlanId == plan.Id)
                    .ToListAsync();

                int? GetFeatureLimitInt(string key)
                {
                    var feature = planFeatures.FirstOrDefault(pf => pf.FeatureKey == key);
                    if (feature == null) return null;
                    var vt = feature.ValueType?.ToUpperInvariant() ?? string.Empty;
                    if (vt.Contains("INT")) return feature.ValueInt;
                    if (vt.Contains("BOOL")) return feature.ValueBool == true ? 1 : 0;
                    if (vt.Contains("STR") || vt.Contains("STRING"))
                    {
                        if (int.TryParse(feature.ValueStr, out var parsed)) return parsed;
                        return null;
                    }
                    return null;
                }

                bool GetFeatureBool(string key)
                {
                    var feature = planFeatures.FirstOrDefault(pf => pf.FeatureKey == key);
                    if (feature == null) return false;
                    var vt = feature.ValueType?.ToUpperInvariant() ?? string.Empty;
                    if (vt.Contains("BOOL")) return feature.ValueBool == true;
                    if (vt.Contains("INT")) return (feature.ValueInt ?? 0) > 0;
                    if (!string.IsNullOrEmpty(feature.ValueStr))
                    {
                        return bool.TryParse(feature.ValueStr, out var b) && b;
                    }
                    return false;
                }

                int? jobPostsLimit = GetFeatureLimitInt("POST_JOBS_PER_MONTH");
                int? flashJobsLimit = GetFeatureLimitInt("FLASH_JOBS_PER_MONTH");
                int? featuredJobsLimit = GetFeatureLimitInt("FEATURED_BADGE");
                int? applicationsLimit = GetFeatureLimitInt("APPLICATIONS");
                int? maxActiveJobs = GetFeatureLimitInt("MAX_ACTIVE_JOBS");
                int? boostCountPerMonth = GetFeatureLimitInt("BOOST_COUNT_PER_MONTH");

                var jobPostsUsed = await _context.Jobs
                    .Where(j => j.EmployerId == userId &&
                               j.CreatedAt >= subscription.StartAt &&
                               j.CreatedAt <= subscription.EndAt)
                    .CountAsync();

                var flashJobsUsed = await _context.Jobs
                    .Where(j => j.EmployerId == userId &&
                               j.IsFlashJob &&
                               j.CreatedAt >= subscription.StartAt &&
                               j.CreatedAt <= subscription.EndAt)
                    .CountAsync();

                int featuredJobsUsed = 0;
                try
                {
                    featuredJobsUsed = await _context.Jobs
                        .Where(j => j.EmployerId == userId &&
                                   EF.Property<bool?>(j, "IsFeatured") == true &&
                                   j.CreatedAt >= subscription.StartAt &&
                                   j.CreatedAt <= subscription.EndAt)
                        .CountAsync();
                }
                catch
                {
                }

                var applicationsReceived = await _context.Applications
                    .Where(a => a.Job.EmployerId == userId &&
                               a.AppliedAt >= subscription.StartAt &&
                               a.AppliedAt <= subscription.EndAt)
                    .CountAsync();

                var activeJobs = await _context.Jobs
                    .Where(j => j.EmployerId == userId && j.Status == "OPEN")
                    .CountAsync();

                var daysRemaining = (int)(subscription.EndAt - DateTime.UtcNow).TotalDays;

                usageModel = new CurrentUsageViewModel
                {
                    SubscriptionId = subscription.Id,
                    PlanName = plan.Name,
                    PlanType = plan.Name,
                    StartDate = subscription.StartAt,
                    EndDate = subscription.EndAt,
                    IsActive = subscription.Status == "ACTIVE",
                    DaysRemaining = daysRemaining > 0 ? daysRemaining : 0,

                    JobPostsLimit = jobPostsLimit,
                    JobPostsUsed = jobPostsUsed,

                    FlashJobsLimit = flashJobsLimit,
                    FlashJobsUsed = flashJobsUsed,

                    FeaturedJobsLimit = featuredJobsLimit,
                    FeaturedJobsUsed = featuredJobsUsed,

                    ApplicationsLimit = applicationsLimit,
                    ApplicationsReceived = applicationsReceived,

                    MaxActiveJobs = maxActiveJobs,
                    BoostCountPerMonth = boostCountPerMonth,

                    PriorityListing = GetFeatureBool("PRIORITY_LISTING"),
                    FeaturedBadge = GetFeatureBool("FEATURED_BADGE"),
                    BoostAvailable = GetFeatureBool("BOOST_AVAILABLE"),
                    AdvancedAnalytics = GetFeatureBool("ADVANCED_ANALYTICS"),
                    ExportData = GetFeatureBool("EXPORT_DATA"),
                    CandidateSearch = GetFeatureBool("CANDIDATE_SEARCH"),
                    CustomBranding = GetFeatureBool("CUSTOM_BRANDING"),
                    CompanyPage = GetFeatureBool("COMPANY_PAGE"),
                    PrioritySupport = GetFeatureBool("PRIORITY_SUPPORT"),
                    DedicatedAccountManager = GetFeatureBool("DEDICATED_ACCOUNT_MANAGER"),
                    AutoApply = GetFeatureBool("AUTO_APPLY"),
                    PriorityApplication = GetFeatureBool("PRIORITY_APPLICATION"),
                    HideProfileAds = GetFeatureBool("HIDE_PROFILE_ADS"),

                    ActiveJobs = activeJobs
                };
            }

            return View(usageModel);
        }

        //[HttpGet("VnPayReturn")]
        //public async Task<IActionResult> VnPayReturn()
        //{
        //    // capture query params
        //    var queryDict = Request.Query.ToDictionary(k => k.Key, v => v.Value.ToString());
        //    var verified = await _paymentService.VerifyVNPayCallbackAsync(queryDict);

        //    if (!verified)
        //    {
        //        // show failure page
        //        return View("PaymentResult", new PaymentResultViewModel { Success = false, Message = "Signature mismatch" });
        //    }

        //    // read response code and transaction ref
        //    queryDict.TryGetValue("vnp_ResponseCode", out var resp);
        //    queryDict.TryGetValue("vnp_TxnRef", out var txnRef);

        //    if (!ulong.TryParse(txnRef, out var orderId))
        //    {
        //        return View("PaymentResult", new PaymentResultViewModel { Success = false, Message = "Invalid order reference" });
        //    }

        //    // load order & billing payment, update statuses accordingly (atomic)
        //    var order = await _context.BillingOrders.FindAsync(orderId);
        //    if (order == null) return View("PaymentResult", new PaymentResultViewModel { Success = false, Message = "Order not found" });

        //    if (resp == "00") // VNPay success code
        //    {
        //        order.Status = "PAID";
        //        // create BillingPayment record etc.
        //        await _context.SaveChangesAsync();
        //        return View("PaymentResult", new PaymentResultViewModel { Success = true, Message = "Payment successful" });
        //    }

        //    order.Status = "FAILED";
        //    await _context.SaveChangesAsync();
        //    return View("PaymentResult", new PaymentResultViewModel { Success = false, Message = "Payment failed" });
        //}

        // ... rest of controller unchanged
    }

    public class ApplyCouponRequest
    {
        public ulong PlanId { get; set; }
        public string CouponCode { get; set; } = string.Empty;
    }

    public class CreateOrderRequest
    {
        public ulong PlanId { get; set; }
        public string? CouponCode { get; set; }
        public string PaymentMethod { get; set; } = "VNPAY";
    }
}
