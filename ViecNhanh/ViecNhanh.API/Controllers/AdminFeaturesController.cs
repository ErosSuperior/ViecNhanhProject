using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ViecNhanh.Domain.Entities;
using ViecNhanh.Infrastructure.Persistence;
using ViecNhanh.API.ViewModels.Admin;

namespace ViecNhanh.API.Controllers;

[Authorize(Roles = "ADMIN")]
[Route("admin/features")]
public class AdminFeaturesController : Controller
{
    private readonly AppDbContext _context;

    public AdminFeaturesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var features = await _context.FeatureDefinitions
            .Include(f => f.PlanFeatures)
            .OrderBy(f => f.FeatureKey)
            .ToListAsync();

        var featureList = features.Select(f => new FeatureDefinitionListItem
        {
            Id = f.Id,
            FeatureKey = f.FeatureKey,
            FeatureName = f.FeatureName,
            Description = f.Description,
            ValueType = f.ValueType,
            DefaultValue = f.DefaultValue,
            IsActive = f.IsActive ?? false,
            UsageCount = f.PlanFeatures.Count
        }).ToList();

        var viewModel = new FeatureDefinitionsViewModel
        {
            Features = featureList
        };

        return View("~/Views/Admin/FeatureDefinitions.cshtml", viewModel);
    }

    [HttpGet("create")]
    public IActionResult Create()
    {
        var viewModel = new FeatureDefinitionDetailViewModel();
        return View("FeatureDefinitionEdit", viewModel);
    }

    [HttpGet("{id}/edit")]
    public async Task<IActionResult> Edit(ulong id)
    {
        var feature = await _context.FeatureDefinitions.FindAsync(id);
        if (feature == null)
            return NotFound();

        var viewModel = new FeatureDefinitionDetailViewModel
        {
            Id = feature.Id,
            FeatureKey = feature.FeatureKey,
            FeatureName = feature.FeatureName,
            Description = feature.Description,
            ValueType = feature.ValueType,
            DefaultValue = feature.DefaultValue,
            IsActive = feature.IsActive ?? false
        };

        return View("~/Views/Admin/FeatureDefinitionEdit.cshtml", viewModel);
    }

    [HttpPost("save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(FeatureDefinitionDetailViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Dữ liệu không hợp lệ";
            return View("~/Views/Admin/FeatureDefinitionEdit.cshtml", model);
        }

        FeatureDefinition feature;

        if (model.Id.HasValue)
        {
            // Update existing feature
            feature = await _context.FeatureDefinitions.FindAsync(model.Id.Value);
            if (feature == null)
                return NotFound();

            feature.FeatureName = model.FeatureName ?? string.Empty;
            feature.Description = model.Description;
            feature.ValueType = model.ValueType ?? string.Empty;
            feature.DefaultValue = model.DefaultValue;
            feature.IsActive = model.IsActive;
            feature.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            // Create new feature
            feature = new FeatureDefinition
            {
                FeatureKey = model.FeatureKey,
                FeatureName = model.FeatureName,
                Description = model.Description,
                ValueType = model.ValueType,
                DefaultValue = model.DefaultValue,
                IsActive = model.IsActive,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.FeatureDefinitions.Add(feature);
        }

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = model.Id.HasValue ? "Đã cập nhật tính năng" : "Đã tạo tính năng mới";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("{id}/toggle")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(ulong id)
    {
        var feature = await _context.FeatureDefinitions.FindAsync(id);
        if (feature == null)
            return NotFound();

        feature.IsActive = !(feature.IsActive ?? false);
        feature.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = (feature.IsActive ?? false) ? "Đã kích hoạt tính năng" : "Đã tắt tính năng";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("{id}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(ulong id)
    {
        var feature = await _context.FeatureDefinitions
            .Include(f => f.PlanFeatures)
            .FirstOrDefaultAsync(f => f.Id == id);

        if (feature == null)
            return NotFound();

        if (feature.PlanFeatures.Any())
        {
            TempData["ErrorMessage"] = "Không thể xóa tính năng đang được sử dụng bởi các gói đăng ký";
            return RedirectToAction(nameof(Index));
        }

        _context.FeatureDefinitions.Remove(feature);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Đã xóa tính năng";
        return RedirectToAction(nameof(Index));
    }
}
