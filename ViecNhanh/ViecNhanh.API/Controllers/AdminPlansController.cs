using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ViecNhanh.API.ViewModels.Admin;
using ViecNhanh.Domain.Entities;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.API.Controllers;

[Authorize(Roles = "ADMIN")]
[Route("admin/plans")]
public class AdminPlansController : Controller
{
    private readonly AppDbContext _context;

    public AdminPlansController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
            var plans = await _context.Plans
            .ToListAsync();

        var planList = new List<PlanListItem>();

        foreach (var plan in plans)
        {
            var subscriberCount = await _context.Subscriptions
                .Where(s => s.PlanId == plan.Id)
                .CountAsync();

            planList.Add(new PlanListItem
            {
                PlanId = plan.Id,
                PlanCode = plan.Code,
                Name = plan.Name,
                Description = plan.Description ?? string.Empty,
                PriceVnd = plan.PriceVnd,
                BillingPeriod = plan.BillingPeriod,
                BillingPeriodCount = (int)plan.PeriodCount,
                TargetRole = plan.TargetRole,
                IsActive = plan.IsActive ?? false,
                SubscriberCount = subscriberCount,
                FeatureCount = plan.PlanFeatures.Count
            });
        }

        var viewModel = new SubscriptionPlansViewModel
        {
            Plans = planList
        };

        return View("~/Views/Admin/SubscriptionPlans.cshtml", viewModel);
    }

    [HttpGet("create")]
    public async Task<IActionResult> Create()
    {
        var features = await _context.FeatureDefinitions
            .Where(f => f.IsActive == true)
            .OrderBy(f => f.FeatureName)
            .ToListAsync();

        var viewModel = new PlanDetailViewModel
        {
            Features = features.Select(f => new PlanFeatureItem
            {
                FeatureKey = f.FeatureKey,
                FeatureName = f.FeatureName,
                ValueType = f.ValueType
            }).ToList()
        };

        return View("~/Views/Admin/SubscriptionPlanEdit.cshtml", viewModel);
    }

    [HttpGet("{id}/edit")]
    public async Task<IActionResult> Edit(ulong id)
    {
        var plan = await _context.Plans
            .Include(p => p.PlanFeatures)
            .ThenInclude(pf => pf.FeatureKeyNavigation)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (plan == null)
            return NotFound();

        var viewModel = new PlanDetailViewModel
        {
            PlanId = plan.Id,
            PlanCode = plan.Code,
            Name = plan.Name,
            Description = plan.Description ?? string.Empty,
            PriceVnd = plan.PriceVnd,
            BillingPeriod = plan.BillingPeriod,
            BillingPeriodCount = (int)plan.PeriodCount,
            TargetRole = plan.TargetRole,
            IsActive = plan.IsActive ?? false,
            Features = plan.PlanFeatures.Select(pf => new PlanFeatureItem
            {
                FeatureKey = pf.FeatureKey,
                FeatureName = pf.FeatureKeyNavigation?.FeatureName ?? pf.FeatureKey,
                ValueType = pf.ValueType,
                ValueBool = pf.ValueBool,
                ValueInt = pf.ValueInt,
                ValueStr = pf.ValueStr
            }).ToList()
        };

        return View("~/Views/Admin/SubscriptionPlanEdit.cshtml", viewModel);
    }

    [HttpPost("save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(PlanDetailViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Dữ liệu không hợp lệ";
            return View("~/Views/Admin/SubscriptionPlanEdit.cshtml", model);
        }

        Plan plan;

        if (model.PlanId.HasValue)
        {
            // Update existing plan
            plan = await _context.Plans
                .Include(p => p.PlanFeatures)
                .FirstOrDefaultAsync(p => p.Id == model.PlanId.Value);

            if (plan == null)
                return NotFound();

            plan.Name = model.Name;
            plan.Description = model.Description ?? string.Empty;
            plan.PriceVnd = model.PriceVnd;
            plan.BillingPeriod = model.BillingPeriod;
            plan.PeriodCount = (uint)model.BillingPeriodCount;
            plan.TargetRole = model.TargetRole;
            plan.IsActive = model.IsActive;
            plan.UpdatedAt = DateTime.UtcNow;

            // Remove old features
            _context.PlanFeatures.RemoveRange(plan.PlanFeatures);
        }
        else
        {
            // Create new plan
            plan = new Plan
            {
                Code = model.PlanCode,
                Name = model.Name,
                Description = model.Description,
                PriceVnd = model.PriceVnd,
                BillingPeriod = model.BillingPeriod,
                PeriodCount = (uint)model.BillingPeriodCount,
                TargetRole = model.TargetRole,
                IsActive = model.IsActive,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Plans.Add(plan);
            await _context.SaveChangesAsync(); // Save to get plan.Id
        }

        // Add new features
        foreach (var feature in model.Features.Where(f => 
            (f.ValueBool.HasValue && f.ValueBool.Value) || f.ValueInt.HasValue || !string.IsNullOrEmpty(f.ValueStr)))
        {
            var planFeature = new PlanFeature
            {
                PlanId = plan.Id,
                FeatureKey = feature.FeatureKey,
                ValueType = feature.ValueType,
                ValueBool = feature.ValueBool,
                ValueInt = feature.ValueInt,
                ValueStr = feature.ValueStr,
                CreatedAt = DateTime.UtcNow
            };

            _context.PlanFeatures.Add(planFeature);
        }

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = model.PlanId.HasValue ? "Đã cập nhật gói đăng ký" : "Đã tạo gói đăng ký mới";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("{id}/toggle")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(ulong id)
    {
        var plan = await _context.Plans.FindAsync(id);
        if (plan == null)
            return NotFound();

        plan.IsActive = !(plan.IsActive ?? false);
        plan.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = (plan.IsActive ?? false) ? "Đã kích hoạt gói" : "Đã tắt gói";
        return RedirectToAction(nameof(Index));
    }
}
