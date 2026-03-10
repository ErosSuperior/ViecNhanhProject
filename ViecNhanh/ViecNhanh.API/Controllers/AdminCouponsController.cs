using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ViecNhanh.Domain.Entities;
using ViecNhanh.Infrastructure.Persistence;
using ViecNhanh.API.ViewModels.Admin;

namespace ViecNhanh.API.Controllers;

[Authorize(Roles = "ADMIN")]
[Route("admin/coupons")]
public class AdminCouponsController : Controller
{
    private readonly AppDbContext _context;

    public AdminCouponsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? status)
    {
        var query = _context.Coupons.AsQueryable();

        // Filter by status
        if (status == "active")
        {
            query = query.Where(c => c.IsActive == true && (c.ValidTo == null || c.ValidTo > DateTime.UtcNow));
        }
        else if (status == "expired")
        {
            query = query.Where(c => c.ValidTo != null && c.ValidTo < DateTime.UtcNow);
        }
        else if (status == "inactive")
        {
            query = query.Where(c => c.IsActive == false);
        }

        var coupons = await query
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

        var couponList = coupons.Select(c => new CouponListItem
        {
            Id = c.Id,
            Code = c.Code,
            DiscountType = c.DiscountType,
            DiscountValue = c.DiscountValue,
            MaxRedemptions = c.MaxRedemptions,
            RedeemedCount = c.RedeemedCount,
            ValidFrom = c.ValidFrom,
            ValidTo = c.ValidTo,
            IsActive = c.IsActive ?? false,
            IsExpired = c.ValidTo.HasValue && c.ValidTo < DateTime.UtcNow,
            UsagePercent = c.MaxRedemptions.HasValue && c.MaxRedemptions > 0
                ? (decimal)c.RedeemedCount / c.MaxRedemptions.Value * 100
                : 0
        }).ToList();

        var viewModel = new CouponsViewModel
        {
            Coupons = couponList,
            StatusFilter = status
        };

        return View("~/Views/Admin/CouponManagement.cshtml", viewModel);
    }

    [HttpGet("create")]
    public IActionResult Create()
    {
        var viewModel = new CouponDetailViewModel();
        return View("~/Views/Admin/CouponEdit.cshtml", viewModel);
    }

    [HttpGet("{id}/edit")]
    public async Task<IActionResult> Edit(ulong id)
    {
        var coupon = await _context.Coupons.FindAsync(id);
        if (coupon == null)
            return NotFound();

        var viewModel = new CouponDetailViewModel
        {
            Id = coupon.Id,
            Code = coupon.Code,
            DiscountType = coupon.DiscountType,
            DiscountValue = coupon.DiscountValue,
            MaxRedemptions = coupon.MaxRedemptions,
            ValidFrom = coupon.ValidFrom,
            ValidTo = coupon.ValidTo,
            IsActive = coupon.IsActive ?? false,
            RedeemedCount = coupon.RedeemedCount
        };

        return View("~/Views/Admin/CouponEdit.cshtml", viewModel);
    }

    [HttpPost("save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(CouponDetailViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Dữ liệu không hợp lệ";
            return View("~/Views/Admin/CouponEdit.cshtml", model);
        }

        // Validate discount value based on type
        if (model.DiscountType == "PERCENT" && (model.DiscountValue < 0 || model.DiscountValue > 100))
        {
            TempData["ErrorMessage"] = "Giá trị giảm giá phần trăm phải từ 0-100";
            return View("~/Views/Admin/CouponEdit.cshtml", model);
        }

        // Validate date range
        if (model.ValidFrom.HasValue && model.ValidTo.HasValue && model.ValidFrom > model.ValidTo)
        {
            TempData["ErrorMessage"] = "Ngày bắt đầu không thể sau ngày kết thúc";
            return View("~/Views/Admin/CouponEdit.cshtml", model);
        }

        Coupon coupon;

        if (model.Id.HasValue)
        {
            // Update existing coupon
            coupon = await _context.Coupons.FindAsync(model.Id.Value);
            if (coupon == null)
                return NotFound();

            coupon.DiscountType = model.DiscountType ?? string.Empty;
            coupon.DiscountValue = model.DiscountValue;
            coupon.MaxRedemptions = model.MaxRedemptions;
            coupon.ValidFrom = model.ValidFrom;
            coupon.ValidTo = model.ValidTo;
            coupon.IsActive = model.IsActive;
        }
        else
        {
            // Check for duplicate code
            var existingCoupon = await _context.Coupons.FirstOrDefaultAsync(c => c.Code == model.Code);
            if (existingCoupon != null)
            {
                TempData["ErrorMessage"] = "Mã coupon đã tồn tại";
                return View("~/Views/Admin/CouponEdit.cshtml", model);
            }

            // Create new coupon
            coupon = new Coupon
            {
                Code = model.Code.ToUpper(),
                DiscountType = model.DiscountType,
                DiscountValue = model.DiscountValue,
                MaxRedemptions = model.MaxRedemptions,
                RedeemedCount = 0,
                ValidFrom = model.ValidFrom,
                ValidTo = model.ValidTo,
                IsActive = model.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            _context.Coupons.Add(coupon);
        }

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = model.Id.HasValue ? "Đã cập nhật coupon" : "Đã tạo coupon mới";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("{id}/toggle")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(ulong id)
    {
        var coupon = await _context.Coupons.FindAsync(id);
        if (coupon == null)
            return NotFound();

        coupon.IsActive = !(coupon.IsActive ?? false);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = (coupon.IsActive ?? false) ? "Đã kích hoạt coupon" : "Đã tắt coupon";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("{id}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(ulong id)
    {
        var coupon = await _context.Coupons
            .Include(c => c.BillingOrders)
            .Include(c => c.CouponRedemptions)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (coupon == null)
            return NotFound();

        if (coupon.BillingOrders.Any() || coupon.CouponRedemptions.Any())
        {
            TempData["ErrorMessage"] = "Không thể xóa coupon đã được sử dụng";
            return RedirectToAction(nameof(Index));
        }

        _context.Coupons.Remove(coupon);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Đã xóa coupon";
        return RedirectToAction(nameof(Index));
    }
}
