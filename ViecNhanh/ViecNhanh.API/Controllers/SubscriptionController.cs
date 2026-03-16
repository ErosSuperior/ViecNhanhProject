using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.Json;
using ViecNhanh.API.ViewModels.Employer;
using ViecNhanh.Domain.Entities;
using ViecNhanh.Infrastructure.Persistence;
using ViecNhanh.Infrastructure.Services;
using VNPAY;
using VNPAY.Extensions;
using VNPAY.Models;
using VNPAY.Models.Enums;
using VNPAY.Models.Exceptions;

namespace ViecNhanh.API.Controllers
{
    [Authorize(Roles = "EMPLOYER")]
    [Route("[controller]")]
    public class SubscriptionController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IVnpayClient _vnpayClient;
        //private readonly PaymentService _paymentService;

        public SubscriptionController(AppDbContext context, IVnpayClient vnpayClient)
        {
            _context = context;
            _vnpayClient = vnpayClient;
        }

        [HttpGet]
        [HttpGet("Index")]
        [Route("")]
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


        [HttpPost("ProcessPayment")]
        public async Task<IActionResult> ProcessPayment([FromForm] CreateOrderRequest request)
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var user = await _context.Users.FindAsync(userId);

            // Access posted values
            var planId = request.PlanId;
            var paymentMethod = request.PaymentMethod;

            if (planId == 0 || string.IsNullOrEmpty(paymentMethod))
            {
                return BadRequest("Plan not exist or deactivated!");
            }

            var plan = await _context.Plans
                .FirstOrDefaultAsync(p => p.Id == request.PlanId && p.IsActive == true);

            if (plan == null)
            {
                return BadRequest("Plan not exist or deactivated!");
            }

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
            var orderCode = $"ORD{DateTime.UtcNow:yyyyMMddHHmmss}uid{userId}";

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

            switch (paymentMethod)
            {
                case "VNPAY":
                    var vnpayrequest = new VnpayPaymentRequest
                    {
                        Money = (double)finalAmount, // Số tiền thanh toán (ví dụ: 10.000 VND)
                        Description = "Thanh toan don hang nguoi dung: " + orderCode , // Mô tả giao dịch
                        BankCode = BankCode.ANY, // Tùy chọn. Mã phương thức thanh toán. Mặc định là tất cả phương thức giao dịch
                        Language = DisplayLanguage.Vietnamese // Tùy chọn. Mặc định là tiếng Việt
                    };
                    var paymentUrlInfor = _vnpayClient.CreatePaymentUrl(vnpayrequest);
                    var paymentUrl = paymentUrlInfor.Url;
                    return Redirect(paymentUrl);

                case "BANK_TRANSFER":
                    // Build QR code URL from Sepay configuration
                    var sepayConfig = HttpContext.RequestServices.GetRequiredService<IConfiguration>().GetSection("Sepay");
                    var baseQrUrl = sepayConfig["MyAccountImgUrl"] ?? "";
                    var amountParam = sepayConfig["AmmountTransactTemp"] ?? "amount=";
                    var infoParam = sepayConfig["InfoTransactTemp"] ?? "&addInfo=";
                    
                    // Build the full QR URL: baseUrl + amount={finalAmount} + &addInfo={orderCode}
                    var qrCodeUrl = $"{baseQrUrl}{amountParam}{(int)finalAmount}{infoParam}{orderCode}";
                    
                    var bankTransferViewModel = new BankTransferViewModel
                    {
                        OrderCode = orderCode,
                        PlanName = plan.Name,
                        Amount = finalAmount,
                        QrCodeUrl = qrCodeUrl,
                        TransferContent = orderCode,
                        CreatedAt = DateTime.UtcNow,
                        ExpiresAt = DateTime.UtcNow.AddHours(24), // Order expires in 24 hours
                        BankName = "TPBank",
                        AccountNumber = "00000104256",
                        AccountName = "NGUYEN VAN DAT"
                    };
                    
                    return View("~/Views/Employer/BankTransfer.cshtml", bankTransferViewModel);

                default:
                    break;
            }

            return View();
        }

        /// <summary>
        /// VNPay return URL - handles redirect after VNPay payment
        /// </summary>
        [HttpGet("/Subscription/VnPayReturn")]
        [AllowAnonymous] // VNPay callback shouldn't require auth
        public async Task<IActionResult> VnPayReturn()
        {
            try
            {
                // Get payment result from VNPay
                var paymentResult = _vnpayClient.GetPaymentResult(this.Request);

                // Extract order info from description (format: "Thanh toan don hang nguoi dung: ORD{timestamp}{userId}")
                var description = paymentResult.Description ?? "";
                var orderCodeMatch = description.Split(':').LastOrDefault()?.Trim();

                // Find the order by OrderCode
                var order = await _context.BillingOrders
                    .Include(o => o.Plan)
                    .FirstOrDefaultAsync(o => o.OrderCode == orderCodeMatch && o.Status == "PENDING");

                if (order == null)
                {
                    return View("~/Views/Employer/PaymentResult.cshtml", new PaymentResultViewModel
                    {
                        Success = false,
                        Message = "Không tìm thấy đơn hàng hoặc đơn hàng đã được xử lý"
                    });
                }

                var now = DateTime.UtcNow;

                // Create BillingPayment record
                var billingPayment = new BillingPayment
                {
                    OrderId = order.Id,
                    Provider = "VNPAY",
                    ProviderTxnId = paymentResult.VnpayTransactionId.ToString(),
                    IdempotencyKey = $"VNPAY_{paymentResult.PaymentId}_{paymentResult.VnpayTransactionId}",
                    AmountVnd = order.FinalAmountVnd,
                    Status = "INIT",  // Changed from "PENDING" to match DB constraint
                    RawPayloadJson = JsonSerializer.Serialize(new
                    {
                        PaymentId = paymentResult.PaymentId,
                        Description = paymentResult.Description,
                        Timestamp = paymentResult.Timestamp,
                        VnpayTransactionId = paymentResult.VnpayTransactionId,
                        CardType = paymentResult.CardType,
                        BankCode = paymentResult.BankingInfor?.BankCode,
                        BankTransactionId = paymentResult.BankingInfor?.BankTransactionId
                    }),
                    CreatedAt = now,
                    UpdatedAt = now
                };

                _context.BillingPayments.Add(billingPayment);

                // Payment successful - process the subscription
                // Update BillingPayment status
                billingPayment.Status = "SUCCEEDED";  // Changed from "SUCCESS" to match DB constraint
                billingPayment.PaidAt = now;
                billingPayment.UpdatedAt = now;

                // Calculate subscription period based on plan
                var plan = order.Plan;
                var startAt = now;
                var endAt = plan.BillingPeriod.ToUpperInvariant() switch
                {
                    "DAY" => startAt.AddDays(plan.PeriodCount),
                    "WEEK" => startAt.AddDays(plan.PeriodCount * 7),
                    "MONTH" => startAt.AddMonths((int)plan.PeriodCount),
                    "YEAR" => startAt.AddYears((int)plan.PeriodCount),
                    _ => startAt.AddMonths((int)plan.PeriodCount) // Default to months
                };

                // Cancel user's current active subscription if exists
                var userId = order.UserId;
                var currentSubscription = await _context.Subscriptions
                    .Where(s => s.UserId == userId && s.Status == "ACTIVE")
                    .FirstOrDefaultAsync();

                if (currentSubscription != null)
                {
                    // Mark old subscription as expired (replaced by new subscription)
                    currentSubscription.Status = "EXPIRED";  // Changed from "CANCELLED" to match DB constraint
                    currentSubscription.CancelledAt = now;
                    currentSubscription.UpdatedAt = now;

                    // Delete old subscription usages
                    var oldUsages = await _context.SubscriptionUsages
                        .Where(su => su.SubscriptionId == currentSubscription.Id)
                        .ToListAsync();

                    _context.SubscriptionUsages.RemoveRange(oldUsages);
                }

                // Create new Subscription
                var newSubscription = new Subscription
                {
                    UserId = userId,
                    PlanId = plan.Id,
                    Status = "ACTIVE",
                    StartAt = startAt,
                    EndAt = endAt,
                    AutoRenew = false,
                    CreatedAt = now,
                    UpdatedAt = now
                };

                _context.Subscriptions.Add(newSubscription);
                await _context.SaveChangesAsync(); // Save to get the new subscription ID

                // Update BillingOrder with subscription link and status
                order.SubscriptionId = newSubscription.Id;
                order.Status = "PAID";
                order.UpdatedAt = now;

                // Initialize subscription usages for the new subscription (with 0 usage)
                var periodStart = DateOnly.FromDateTime(new DateTime(now.Year, now.Month, 1));
                var periodEnd = periodStart.AddMonths(1).AddDays(-1);

                // Get plan features that have usage limits (INT type features)
                var planFeatures = await _context.PlanFeatures
                    .Where(pf => pf.PlanId == plan.Id && pf.ValueType != null)
                    .ToListAsync();

                var usageKeys = new[] { "POST_JOBS_PER_MONTH", "FLASH_JOBS_PER_MONTH", "FEATURED_BADGE", "APPLICATIONS", "MAX_ACTIVE_JOBS", "BOOST_COUNT_PER_MONTH" };

                foreach (var key in usageKeys)
                {
                    var feature = planFeatures.FirstOrDefault(pf => pf.FeatureKey == key);
                    if (feature != null)
                    {
                        var usage = new SubscriptionUsage
                        {
                            SubscriptionId = newSubscription.Id,
                            PeriodStart = periodStart,
                            PeriodEnd = periodEnd,
                            UsageKey = key,
                            UsedCount = 0,
                            CreatedAt = now,
                            UpdatedAt = now
                        };
                        _context.SubscriptionUsages.Add(usage);
                    }
                }

                await _context.SaveChangesAsync();

                return View("~/Views/Employer/PaymentResult.cshtml", new PaymentResultViewModel
                {
                    Success = true,
                    Message = "Thanh toán thành công!",
                    OrderCode = order.OrderCode,
                    PlanName = plan.Name,
                    Amount = order.FinalAmountVnd,
                    TransactionId = paymentResult.VnpayTransactionId.ToString(),
                    PaidAt = now
                });
            }
            catch (VnpayException ex)
            {
                // Payment failed or cancelled
                return View("~/Views/Employer/PaymentResult.cshtml", new PaymentResultViewModel
                {
                    Success = false,
                    Message = $"Thanh toán thất bại: {ex.Message}"
                });
            }
            catch (Exception ex)
            {
                return View("~/Views/Employer/PaymentResult.cshtml", new PaymentResultViewModel
                {
                    Success = false,
                    Message = "Có lỗi xảy ra trong quá trình xử lý thanh toán. Vui lòng liên hệ hỗ trợ."
                });
            }
        }

        /// <summary>
        /// Momo return URL - handles redirect after Momo payment
        /// </summary>
        [HttpGet("MomoReturn")]
        public async Task<IActionResult> MomoReturn()
        {
            // TODO: Verify Momo callback signature
            var orderId = Request.Query["orderId"].ToString();
            var resultCode = Request.Query["resultCode"].ToString();

            if (!ulong.TryParse(orderId, out var id))
            {
                return View("~/Views/Employer/PaymentResult.cshtml", new { Success = false, Message = "Invalid order reference" });
            }

            var order = await _context.BillingOrders.FindAsync(id);
            if (order == null)
            {
                return View("~/Views/Employer/PaymentResult.cshtml", new { Success = false, Message = "Order not found" });
            }

            if (resultCode == "0")
            {
                order.Status = "PAID";
                await _context.SaveChangesAsync();
                return View("~/Views/Employer/PaymentResult.cshtml", new { Success = true, Message = "Thanh toán thành công!" });
            }

            order.Status = "FAILED";
            await _context.SaveChangesAsync();
            return View("~/Views/Employer/PaymentResult.cshtml", new { Success = false, Message = "Thanh toán thất bại" });
        }

        /// <summary>
        /// API endpoint to check bank transfer payment status.
        /// Called by the BankTransfer page to poll for payment confirmation.
        /// </summary>
        [HttpGet("CheckPaymentStatus/{orderCode}")]
        public async Task<IActionResult> CheckPaymentStatus(string orderCode)
        {
            if (string.IsNullOrEmpty(orderCode))
            {
                return Json(new { success = false, status = "INVALID", message = "Invalid order code" });
            }

            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var order = await _context.BillingOrders
                .Include(o => o.Plan)
                .Include(o => o.BillingPayments)
                .FirstOrDefaultAsync(o => o.OrderCode == orderCode && o.UserId == userId);

            if (order == null)
            {
                return Json(new { success = false, status = "NOT_FOUND", message = "Order not found" });
            }

            // Check if order is expired (24 hours)
            if (order.Status == "PENDING" && order.CreatedAt.AddHours(24) < DateTime.UtcNow)
            {
                // Mark as expired
                order.Status = "EXPIRED";
                order.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }

            // Get transaction ID from BillingPayment if exists
            var payment = order.BillingPayments.FirstOrDefault(p => p.Status == "SUCCEEDED");
            var transactionId = payment?.ProviderTxnId;
            var paidAt = payment?.PaidAt;

            return Json(new
            {
                success = order.Status == "PAID",
                status = order.Status,
                orderCode = order.OrderCode,
                planName = order.Plan?.Name,
                amount = order.FinalAmountVnd,
                transactionId = transactionId,
                paidAt = paidAt?.ToString("o"),
                message = order.Status switch
                {
                    "PAID" => "Thanh toan thanh cong!",
                    "PENDING" => "Dang cho thanh toan...",
                    "EXPIRED" => "Don hang da het han",
                    "FAILED" => "Thanh toan that bai",
                    _ => "Trang thai khong xac dinh"
                }
            });
        }

        /// <summary>
        /// Bank Transfer Success Result Page - displays payment success after bank transfer confirmation
        /// </summary>
        [HttpGet("BankTransferResult/{orderCode}")]
        public async Task<IActionResult> BankTransferResult(string orderCode)
        {
            if (string.IsNullOrEmpty(orderCode))
            {
                return RedirectToAction("Index");
            }

            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var order = await _context.BillingOrders
                .Include(o => o.Plan)
                .Include(o => o.BillingPayments)
                .FirstOrDefaultAsync(o => o.OrderCode == orderCode && o.UserId == userId);

            if (order == null)
            {
                return View("~/Views/Employer/PaymentResult.cshtml", new PaymentResultViewModel
                {
                    Success = false,
                    Message = "Khong tim thay don hang"
                });
            }

            var payment = order.BillingPayments.FirstOrDefault(p => p.Status == "SUCCEEDED");

            if (order.Status == "PAID")
            {
                return View("~/Views/Employer/PaymentResult.cshtml", new PaymentResultViewModel
                {
                    Success = true,
                    Message = "Thanh toan thanh cong!",
                    OrderCode = order.OrderCode,
                    PlanName = order.Plan?.Name,
                    Amount = order.FinalAmountVnd,
                    TransactionId = payment?.ProviderTxnId,
                    PaidAt = payment?.PaidAt ?? DateTime.UtcNow
                });
            }
            else
            {
                return View("~/Views/Employer/PaymentResult.cshtml", new PaymentResultViewModel
                {
                    Success = false,
                    Message = order.Status == "EXPIRED" 
                        ? "Don hang da het han" 
                        : "Thanh toan chua hoan tat",
                    OrderCode = order.OrderCode
                });
            }
        }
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

    public class PaymentResultViewModel
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? OrderCode { get; set; }
        public string? PlanName { get; set; }
        public decimal? Amount { get; set; }
        public string? TransactionId { get; set; }
        public DateTime? PaidAt { get; set; }
        public string AmountDisplay => Amount.HasValue ? Amount.Value.ToString("N0") + " VND" : "";
    }
}
