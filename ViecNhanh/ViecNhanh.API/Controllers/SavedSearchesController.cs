using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ViecNhanh.API.ViewModels.SavedSearches;
using ViecNhanh.Domain.Entities;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.API.Controllers;

[Authorize]
public class SavedSearchesController : Controller
{
    private readonly AppDbContext _context;

    public SavedSearchesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var savedSearches = await _context.SavedSearches
            .Where(ss => ss.UserId == userId)
            .OrderByDescending(ss => ss.CreatedAt)
            .ToListAsync();

        var viewModel = new SavedSearchesViewModel
        {
            SavedSearches = savedSearches.Select(ss => new SavedSearchListItem
            {
                Id = ss.Id,
                Name = ss.Name,
                Criteria = JsonSerializer.Deserialize<SearchCriteria>(ss.SearchCriteriaJson) ?? new SearchCriteria(),
                NotificationEnabled = ss.NotificationEnabled,
                CreatedAt = ss.CreatedAt
            }).ToList()
        };

        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        // Lấy search criteria từ query string nếu có
        var criteria = new SearchCriteria
        {
            Keywords = Request.Query["keywords"],
            CategoryId = ulong.TryParse(Request.Query["categoryId"], out var catId) ? catId : null,
            JobType = Request.Query["jobType"],
            MinSalary = decimal.TryParse(Request.Query["minSalary"], out var minSal) ? minSal : null,
            MaxSalary = decimal.TryParse(Request.Query["maxSalary"], out var maxSal) ? maxSal : null,
            City = Request.Query["city"],
            District = Request.Query["district"],
            IsFlashJob = Request.Query["isFlashJob"] == "true" ? true : null
        };

        var viewModel = new SavedSearchDetailViewModel
        {
            Criteria = criteria,
            NotificationEnabled = false
        };

        await LoadViewData();
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SavedSearchDetailViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadViewData();
            return View(model);
        }

        var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // Check limit - max 10 saved searches per user
        var existingCount = await _context.SavedSearches.CountAsync(ss => ss.UserId == userId);
        if (existingCount >= 10)
        {
            TempData["ErrorMessage"] = "Bạn chỉ có thể lưu tối đa 10 tìm kiếm";
            await LoadViewData();
            return View(model);
        }

        var savedSearch = new SavedSearch
        {
            UserId = userId,
            Name = model.Name,
            SearchCriteriaJson = JsonSerializer.Serialize(model.Criteria),
            NotificationEnabled = model.NotificationEnabled,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.SavedSearches.Add(savedSearch);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Đã lưu tìm kiếm thành công!";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(ulong id)
    {
        var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var savedSearch = await _context.SavedSearches
            .FirstOrDefaultAsync(ss => ss.Id == id && ss.UserId == userId);

        if (savedSearch == null)
            return NotFound();

        var viewModel = new SavedSearchDetailViewModel
        {
            Id = savedSearch.Id,
            Name = savedSearch.Name,
            Criteria = JsonSerializer.Deserialize<SearchCriteria>(savedSearch.SearchCriteriaJson) ?? new SearchCriteria(),
            NotificationEnabled = savedSearch.NotificationEnabled
        };

        await LoadViewData();
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(SavedSearchDetailViewModel model)
    {
        if (!model.Id.HasValue)
            return BadRequest();

        if (!ModelState.IsValid)
        {
            await LoadViewData();
            return View(model);
        }

        var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var savedSearch = await _context.SavedSearches
            .FirstOrDefaultAsync(ss => ss.Id == model.Id.Value && ss.UserId == userId);

        if (savedSearch == null)
            return NotFound();

        savedSearch.Name = model.Name;
        savedSearch.SearchCriteriaJson = JsonSerializer.Serialize(model.Criteria);
        savedSearch.NotificationEnabled = model.NotificationEnabled;
        savedSearch.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Đã cập nhật tìm kiếm thành công!";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(ulong id)
    {
        var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var savedSearch = await _context.SavedSearches
            .FirstOrDefaultAsync(ss => ss.Id == id && ss.UserId == userId);

        if (savedSearch == null)
            return NotFound();

        _context.SavedSearches.Remove(savedSearch);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Đã xóa tìm kiếm thành công!";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Execute(ulong id)
    {
        var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var savedSearch = await _context.SavedSearches
            .FirstOrDefaultAsync(ss => ss.Id == id && ss.UserId == userId);

        if (savedSearch == null)
            return Json(new { success = false, message = "Không tìm thấy tìm kiếm đã lưu" });

        var criteria = JsonSerializer.Deserialize<SearchCriteria>(savedSearch.SearchCriteriaJson);
        if (criteria == null)
            return Json(new { success = false, message = "Lỗi đọc tiêu chí tìm kiếm" });

        // Build query string from criteria
        var queryParams = new List<string>();
        
        if (!string.IsNullOrEmpty(criteria.Keywords))
            queryParams.Add($"keywords={Uri.EscapeDataString(criteria.Keywords)}");
        
        if (criteria.CategoryId.HasValue)
            queryParams.Add($"categoryId={criteria.CategoryId}");
        
        if (!string.IsNullOrEmpty(criteria.JobType))
            queryParams.Add($"jobType={criteria.JobType}");
        
        if (criteria.MinSalary.HasValue)
            queryParams.Add($"minSalary={criteria.MinSalary}");
        
        if (criteria.MaxSalary.HasValue)
            queryParams.Add($"maxSalary={criteria.MaxSalary}");
        
        if (!string.IsNullOrEmpty(criteria.City))
            queryParams.Add($"city={Uri.EscapeDataString(criteria.City)}");
        
        if (!string.IsNullOrEmpty(criteria.District))
            queryParams.Add($"district={Uri.EscapeDataString(criteria.District)}");
        
        if (criteria.IsFlashJob.HasValue && criteria.IsFlashJob.Value)
            queryParams.Add("isFlashJob=true");

        var queryString = string.Join("&", queryParams);
        var redirectUrl = $"/Jobs?{queryString}";

        return Json(new { success = true, redirectUrl });
    }

    private async Task LoadViewData()
    {
        ViewBag.Categories = await _context.JobCategories
            .OrderBy(c => c.Name)
            .Select(c => new { c.Id, c.Name })
            .ToListAsync();

        ViewBag.Skills = await _context.Skills
            .OrderBy(s => s.Name)
            .Select(s => new { s.Id, s.Name })
            .ToListAsync();
    }
}
