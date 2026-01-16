using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using ViecNhanh.API.ViewModels.Employer;
using ViecNhanh.Domain.Entities;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.API.Controllers
{
    [Authorize(Roles = "EMPLOYER")]
    public class SubscriptionController : Controller
    {
        private readonly AppDbContext _context;

        public SubscriptionController(AppDbContext context)
        {
            _context = context;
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

            var viewModel = new ViecNhanh.API.ViewModels.Subscription.SubscriptionUsageViewModel();

            if (subscription != null)
            {
                var plan = subscription.Plan;
                
                // Get plan features
                var planFeatures = await _context.PlanFeatures
                    .Where(pf => pf.PlanId == plan.Id)
                    .ToListAsync();

                // Helper to get feature value
                string? GetFeatureValue(string key)
                {
                    var feature = planFeatures.FirstOrDefault(pf => pf.FeatureKey == key);
                    if (feature == null) return null;
                    return feature.ValueType switch
                    {
                        "bool" => feature.ValueBool?.ToString().ToLower(),
                        "int" => feature.ValueInt?.ToString(),
                        "string" => feature.ValueStr,
                        _ => null
                    };
                }

                // Parse limits from plan features
                int? jobPostsLimit = int.TryParse(GetFeatureValue("job_posts"), out var jp) ? jp : null;
                int? flashJobsLimit = int.TryParse(GetFeatureValue("flash_jobs"), out var fj) ? fj : null;
                int? featuredJobsLimit = int.TryParse(GetFeatureValue("featured_jobs"), out var ftj) ? ftj : null;
                int? applicationsLimit = int.TryParse(GetFeatureValue("applications"), out var app) ? app : null;

                // Calculate current usage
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

                var applicationsReceived = await _context.Applications
                    .Where(a => a.Job.EmployerId == userId && 
                               a.AppliedAt >= subscription.StartAt && 
                               a.AppliedAt <= subscription.EndAt)
                    .CountAsync();

                var activeJobs = await _context.Jobs
                    .Where(j => j.EmployerId == userId && j.Status == "OPEN")
                    .CountAsync();

                var totalApplications = await _context.Applications
                    .Where(a => a.Job.EmployerId == userId)
                    .CountAsync();

                var totalSpent = await _context.BillingOrders
                    .Where(p => p.UserId == userId && p.Status == "COMPLETED")
                    .SumAsync(p => (decimal?)p.FinalAmountVnd) ?? 0;

                var daysRemaining = (int)(subscription.EndAt - DateTime.UtcNow).TotalDays;

                viewModel = new ViecNhanh.API.ViewModels.Subscription.SubscriptionUsageViewModel
                {
                    SubscriptionId = subscription.Id,
                    PlanName = plan.Name,
                    PlanType = plan.Name, // Using Name as Type since Type doesn't exist
                    StartDate = subscription.StartAt,
                    EndDate = subscription.EndAt,
                    IsActive = subscription.Status == "ACTIVE",
                    DaysRemaining = daysRemaining > 0 ? daysRemaining : 0,

                    JobPostsLimit = jobPostsLimit,
                    JobPostsUsed = jobPostsUsed,

                    FlashJobsLimit = flashJobsLimit,
                    FlashJobsUsed = flashJobsUsed,

                    FeaturedJobsLimit = featuredJobsLimit,
                    FeaturedJobsUsed = 0, // Not implemented

                    ApplicationsLimit = applicationsLimit,
                    ApplicationsReceived = applicationsReceived,

                    HasSearchFilter = GetFeatureValue("search_filter") == "true",
                    HasAnalytics = GetFeatureValue("analytics") == "true",
                    HasPrioritySupport = GetFeatureValue("priority_support") == "true",
                    HasVerifiedBadge = GetFeatureValue("verified_badge") == "true",

                    CanUpgrade = true, // Check if there's a higher plan
                    
                    ActiveJobs = activeJobs,
                    TotalApplications = totalApplications,
                    TotalSpent = totalSpent
                };

                // Get next available plan (higher tier)
                var nextPlan = await _context.Plans
                    .Where(p => p.IsActive == true && 
                               p.TargetRole == "EMPLOYER" && 
                               p.PriceVnd > plan.PriceVnd)
                    .OrderBy(p => p.PriceVnd)
                    .FirstOrDefaultAsync();

                if (nextPlan != null)
                {
                    viewModel.NextPlanName = nextPlan.Name;
                    viewModel.NextPlanPrice = nextPlan.PriceVnd;
                }
                else
                {
                    viewModel.CanUpgrade = false;
                }
            }

            return View(viewModel);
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
}
