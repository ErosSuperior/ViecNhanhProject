using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using ViecNhanh.API.ViewModels.Employer;
using ViecNhanh.Domain.Entities;
using ViecNhanh.Infrastructure.Persistence;
using NetTopologySuite.Geometries;

namespace ViecNhanh.API.Controllers
{
    [Authorize(Roles = "EMPLOYER")]
    public class EmployerProfileController : Controller
    {
        private readonly AppDbContext _context;

        public EmployerProfileController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? tab = "basic")
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var profile = await _context.EmployerProfiles
                .FirstOrDefaultAsync(ep => ep.UserId == userId);

            if (profile == null)
            {
                // Create default profile
                profile = new EmployerProfile
                {
                    UserId = userId,
                    BusinessName = "Chưa đặt tên",
                    EmployerLegalType = "INDIVIDUAL",
                    AddressText = "",
                    VerificationStatus = "PENDING",
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                _context.EmployerProfiles.Add(profile);
                await _context.SaveChangesAsync();
            }

            // Get reviews
            var reviews = await _context.Reviews
                .Where(r => r.ToUserId == userId)
                .Include(r => r.FromUser)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            var viewModel = new EmployerProfileViewModel
            {
                ActiveTab = tab ?? "basic",
                BasicInfo = new BasicInfoViewModel
                {
                    BusinessName = profile.BusinessName,
                    BusinessType = profile.BusinessType,
                    BusinessPhone = profile.BusinessPhone,
                    BusinessEmail = profile.BusinessEmail,
                    Description = null // TODO: Add Description field to EmployerProfile if needed
                },
                LegalInfo = new LegalInfoViewModel
                {
                    EmployerLegalType = profile.EmployerLegalType,
                    TaxCodeMasked = profile.TaxCodeMasked,
                    BusinessRegNoMasked = profile.BusinessRegNoMasked,
                    VerificationStatus = profile.VerificationStatus
                },
                Location = new LocationViewModel
                {
                    AddressText = profile.AddressText,
                    // TODO: Get latitude/longitude from business_location POINT
                },
                Verification = new VerificationViewModel
                {
                    VerificationStatus = profile.VerificationStatus,
                    VerifiedAt = profile.VerifiedAt,
                    VerifiedByName = profile.VerifiedByNavigation?.DisplayName
                },
                Reviews = new ReviewsViewModel
                {
                    Reviews = reviews.Select(r => new ReviewViewModel
                    {
                        Id = r.Id,
                        ReviewerName = r.FromUser.DisplayName ?? r.FromUser.Email,
                        ReviewerAvatar = r.FromUser.AvatarUrl,
                        Rating = r.Rating,
                        Comment = r.Comment,
                        CreatedAt = r.CreatedAt
                    }).ToList(),
                    AverageRating = reviews.Any() ? (decimal?)reviews.Average(r => (double)r.Rating) : null,
                    TotalReviews = reviews.Count
                }
            };

            return View("Employer/ProfileEdit", viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateBasicInfo(BasicInfoViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return RedirectToAction("Index", new { tab = "basic" });
            }

            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var profile = await _context.EmployerProfiles
                .FirstOrDefaultAsync(ep => ep.UserId == userId);

            if (profile == null)
                return NotFound();

            profile.BusinessName = model.BusinessName;
            profile.BusinessType = model.BusinessType;
            profile.BusinessPhone = model.BusinessPhone;
            profile.BusinessEmail = model.BusinessEmail;
            profile.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đã cập nhật thông tin cơ bản thành công";
            return RedirectToAction("Index", new { tab = "basic" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateLocation(LocationViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return RedirectToAction("Index", new { tab = "location" });
            }

            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var profile = await _context.EmployerProfiles
                .FirstOrDefaultAsync(ep => ep.UserId == userId);

            if (profile == null)
                return NotFound();

            profile.AddressText = model.AddressText;
            
            // TODO: Update business_location POINT if Latitude and Longitude are provided
            // if (model.Latitude.HasValue && model.Longitude.HasValue)
            // {
            //     profile.BusinessLocation = new Point(model.Longitude.Value, model.Latitude.Value) { SRID = 4326 };
            // }
            
            profile.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đã cập nhật địa điểm thành công";
            return RedirectToAction("Index", new { tab = "location" });
        }
    }
}
