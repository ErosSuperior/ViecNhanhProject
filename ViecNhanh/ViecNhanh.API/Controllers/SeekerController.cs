using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViecNhanh.Infrastructure.Persistence;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using ViecNhanh.API.ViewModels.Employer;
using ViecNhanh.Infrastructure.Services;
using VNPAY;
using VNPAY.Models;
using VNPAY.Models.Enums;
using ViecNhanh.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ViecNhanh.API.Controllers
{
    [Route("[controller]")]
    [Authorize(Roles = "JOB_SEEKER")]
    public class SeekerController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IVnpayClient _vnpayClient;

        public SeekerController(AppDbContext context, IVnpayClient vnpayClient)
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

            // Get current subscription for seeker (if any)
            var currentSubscription = await _context.Subscriptions
                .Where(s => s.UserId == userId && s.Status == "ACTIVE")
                .Include(s => s.Plan)
                .OrderByDescending(s => s.CreatedAt)
                .FirstOrDefaultAsync();

            // Get all active plans for JOB_SEEKER role
            var plans = await _context.Plans
                .Where(p => p.IsActive == true && p.TargetRole == "JOB_SEEKER")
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

            // For simplicity reuse the employer subscription view which renders plan list and usage
            return View("~/Views/Seeker/MySubscription.cshtml", viewModel);
        }

        [HttpGet("Checkout/{planId}")]
        public async Task<IActionResult> Checkout(ulong planId)
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var plan = await _context.Plans
                .FirstOrDefaultAsync(p => p.Id == planId && p.IsActive == true && p.TargetRole == "JOB_SEEKER");

            if (plan == null)
                return NotFound();

            var viewModel = new CheckoutViewModel
            {
                PlanId = plan.Id,
                PlanName = plan.Name,
                PriceVnd = plan.PriceVnd,
                FinalAmount = plan.PriceVnd
            };

            return View("~/Views/Seeker/Checkout.cshtml", viewModel);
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
                .FirstOrDefaultAsync(p => p.Id == request.PlanId && p.IsActive == true && p.TargetRole == "JOB_SEEKER");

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
                        Money = (double)finalAmount,
                        Description = "Thanh toan don hang nguoi dung: " + orderCode,
                        BankCode = BankCode.ANY,
                        Language = VNPAY.Models.Enums.DisplayLanguage.Vietnamese
                    };
                    var paymentUrlInfor = _vnpayClient.CreatePaymentUrl(vnpayrequest);
                    var paymentUrl = paymentUrlInfor.Url;
                    return Redirect(paymentUrl);

                case "BANK_TRANSFER":
                    var sepayConfig = HttpContext.RequestServices.GetRequiredService<IConfiguration>().GetSection("Sepay");
                    var baseQrUrl = sepayConfig["MyAccountImgUrl"] ?? "";
                    var amountParam = sepayConfig["AmmountTransactTemp"] ?? "amount=";
                    var infoParam = sepayConfig["InfoTransactTemp"] ?? "&addInfo=";

                    var qrCodeUrl = $"{baseQrUrl}{amountParam}{(int)finalAmount}{infoParam}{orderCode}";

                    var bankTransferViewModel = new BankTransferViewModel
                    {
                        OrderCode = orderCode,
                        PlanName = plan.Name,
                        Amount = finalAmount,
                        QrCodeUrl = qrCodeUrl,
                        TransferContent = orderCode,
                        CreatedAt = DateTime.UtcNow,
                        ExpiresAt = DateTime.UtcNow.AddHours(24),
                        BankName = "TPBank",
                        AccountNumber = "00000104256",
                        AccountName = "NGUYEN VAN DAT"
                    };

                    return View("~/Views/Seeker/BankTransfer.cshtml", bankTransferViewModel);

                default:
                    break;
            }

            return View();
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
                return View("~/Views/Seeker/PaymentResult.cshtml", new PaymentResultViewModel
                {
                    Success = false,
                    Message = "Khong tim thay don hang"
                });
            }

            var payment = order.BillingPayments.FirstOrDefault(p => p.Status == "SUCCEEDED");

            if (order.Status == "PAID")
            {
                return View("~/Views/Seeker/PaymentResult.cshtml", new PaymentResultViewModel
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
                return View("~/Views/Seeker/PaymentResult.cshtml", new PaymentResultViewModel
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
}