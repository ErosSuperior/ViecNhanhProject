using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using ViecNhanh.API.ViewModels.Employer;
using ViecNhanh.Application.Interfaces.Services;
using ViecNhanh.Domain.Entities;
using ViecNhanh.Infrastructure.Persistence;
using NetTopologySuite.Geometries;

namespace ViecNhanh.API.Controllers
{
    [Authorize(Roles = "EMPLOYER")]
    public class EmployerProfileController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ISensitiveDataHasher _sensitiveDataHasher;
        private readonly ILogger<EmployerProfileController> _logger;

        public EmployerProfileController(
            AppDbContext context,
            ISensitiveDataHasher sensitiveDataHasher,
            ILogger<EmployerProfileController> logger)
        {
            _context = context;
            _sensitiveDataHasher = sensitiveDataHasher;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? tab = "basic")
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var profile = await _context.EmployerProfiles
                .FirstOrDefaultAsync(ep => ep.UserId == userId);

            if (profile == null)
            {
                // Get the existing user entity to establish the relationship
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                {
                    return NotFound("User not found");
                }

                // Create default profile with the User navigation property set
                // Default location: Ho Chi Minh City center (or any default coordinates)
                var defaultLocation = new Point(106.6297, 10.8231) { SRID = 4326 };

                profile = new EmployerProfile
                {
                    UserId = userId,
                    User = user,
                    BusinessName = "Chưa đặt tên",
                    EmployerLegalType = "INDIVIDUAL",
                    AddressText = "",
                    BusinessLocation = defaultLocation, // Required: set default location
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

            // Get verification documents
            var verificationDocuments = await _context.EmployerVerificationDocuments
                .Where(d => d.EmployerUserId == userId)
                .OrderByDescending(d => d.CreatedAt)
                .ToListAsync();

            // Extract coordinates from Point (X = Longitude, Y = Latitude in WGS84)
            double? latitude = null;
            double? longitude = null;
            if (profile.BusinessLocation != null && !profile.BusinessLocation.IsEmpty)
            {
                latitude = profile.BusinessLocation.Y;  // Latitude is Y coordinate
                longitude = profile.BusinessLocation.X; // Longitude is X coordinate
            }

            var viewModel = new EmployerProfileViewModel
            {
                ActiveTab = tab ?? "basic",
                BasicInfo = new BasicInfoViewModel
                {
                    BusinessName = profile.BusinessName,
                    BusinessType = profile.BusinessType,
                    BusinessPhone = profile.BusinessPhone,
                    BusinessEmail = profile.BusinessEmail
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
                    Latitude = latitude,
                    Longitude = longitude
                },
                Verification = new VerificationViewModel
                {
                    VerificationStatus = profile.VerificationStatus,
                    VerifiedAt = profile.VerifiedAt,
                    VerifiedByName = profile.VerifiedByNavigation?.DisplayName,
                    Documents = verificationDocuments.Select(d => new VerificationDocumentViewModel
                    {
                        Id = d.Id,
                        DocumentType = d.DocumentType,
                        FileUrl = d.FileUrl,
                        CreatedAt = d.CreatedAt
                    }).ToList()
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

            return View("~/Views/Employer/ProfileEdit.cshtml", viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateBasicInfo([Bind(Prefix = "BasicInfo")] BasicInfoViewModel model)
        {
            if (!ModelState.IsValid)
            {
                LogAndSetValidationErrors("UpdateBasicInfo");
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
        public async Task<IActionResult> UpdateLocation([Bind(Prefix = "Location")] LocationViewModel model)
        {
            if (!ModelState.IsValid)
            {
                LogAndSetValidationErrors("UpdateLocation");
                return RedirectToAction("Index", new { tab = "location" });
            }

            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var profile = await _context.EmployerProfiles
                .FirstOrDefaultAsync(ep => ep.UserId == userId);

            if (profile == null)
                return NotFound();

            // Update address text
            profile.AddressText = model.AddressText;
            
            // Update business_location POINT if Latitude and Longitude are provided
            if (model.Latitude.HasValue && model.Longitude.HasValue)
            {
                // Create Point with SRID 4326 (WGS84 - standard GPS coordinate system)
                // Point constructor: (X = Longitude, Y = Latitude)
                profile.BusinessLocation = new Point(model.Longitude.Value, model.Latitude.Value) { SRID = 4326 };
                
                _logger.LogInformation(
                    "Updated business location for user {UserId}: Lat={Latitude}, Lng={Longitude}", 
                    userId, model.Latitude.Value, model.Longitude.Value);
            }
            
            profile.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đã cập nhật địa điểm thành công";
            return RedirectToAction("Index", new { tab = "location" });
        }

        /// <summary>
        /// Cập nhật thông tin pháp lý (Mã số thuế, Số ĐKKD)
        /// Các dữ liệu nhạy cảm sẽ được hash và mask
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateLegalInfo(LegalInfoUpdateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                LogAndSetValidationErrors("UpdateLegalInfo");
                return RedirectToAction("Index", new { tab = "legal" });
            }

            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var profile = await _context.EmployerProfiles
                .FirstOrDefaultAsync(ep => ep.UserId == userId);

            if (profile == null)
                return NotFound();

            // Cập nhật loại hình pháp lý
            if (!string.IsNullOrEmpty(model.EmployerLegalType))
            {
                profile.EmployerLegalType = model.EmployerLegalType;
            }

            // Hash và mask Mã số thuế
            if (!string.IsNullOrEmpty(model.TaxCode))
            {
                profile.TaxCodeHash = _sensitiveDataHasher.Hash(model.TaxCode);
                profile.TaxCodeMasked = _sensitiveDataHasher.MaskTaxCode(model.TaxCode);
            }

            // Hash và mask Số đăng ký kinh doanh
            if (!string.IsNullOrEmpty(model.BusinessRegNo))
            {
                profile.BusinessRegNoHash = _sensitiveDataHasher.Hash(model.BusinessRegNo);
                profile.BusinessRegNoMasked = _sensitiveDataHasher.MaskBusinessRegNo(model.BusinessRegNo);
            }

            // Đặt trạng thái về PENDING để chờ Staff xác minh
            profile.VerificationStatus = "PENDING";
            profile.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đã cập nhật thông tin pháp lý. Vui lòng chờ xác minh.";
            return RedirectToAction("Index", new { tab = "legal" });
        }

        /// <summary>
        /// Thêm người đại diện pháp lý
        /// CCCD người đại diện sẽ được hash và mask
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddRepresentative(RepresentativeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                LogAndSetValidationErrors("AddRepresentative");
                return RedirectToAction("Index", new { tab = "legal" });
            }

            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            // Kiểm tra CCCD đã tồn tại chưa
            var cccdHash = _sensitiveDataHasher.Hash(model.CccdNumber);
            var existingCccd = await _context.EmployerRepresentatives
                .FirstOrDefaultAsync(r => r.CccdHash == cccdHash);

            if (existingCccd != null)
            {
                TempData["ErrorMessage"] = "CCCD này đã được đăng ký bởi người đại diện khác.";
                return RedirectToAction("Index", new { tab = "legal" });
            }

            var representative = new EmployerRepresentative
            {
                EmployerUserId = userId,
                FullName = model.FullName,
                PositionTitle = model.PositionTitle,
                Phone = model.Phone,
                Email = model.Email,
                CccdHash = cccdHash,
                CccdMasked = _sensitiveDataHasher.MaskCccd(model.CccdNumber),
                VerificationStatus = "PENDING",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.EmployerRepresentatives.Add(representative);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đã thêm người đại diện. Vui lòng chờ xác minh.";
            return RedirectToAction("Index", new { tab = "legal" });
        }

        /// <summary>
        /// Helper method to log validation errors and set TempData for frontend notification
        /// </summary>
        private void LogAndSetValidationErrors(string actionName)
        {
            var errors = ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .Select(x => new
                {
                    Field = x.Key,
                    Errors = x.Value!.Errors.Select(e => e.ErrorMessage).ToList()
                })
                .ToList();

            // Log to console/output
            _logger.LogWarning("[{ActionName}] ModelState validation failed. Invalid fields:", actionName);
            foreach (var error in errors)
            {
                _logger.LogWarning("  - Field '{Field}': {Errors}", error.Field, string.Join("; ", error.Errors));
            }

            // Set TempData for frontend notification
            var errorMessages = errors
                .SelectMany(e => e.Errors.Select(msg => string.IsNullOrEmpty(msg) 
                    ? $"Trường '{e.Field}' không hợp lệ" 
                    : msg))
                .ToList();

            TempData["ErrorMessage"] = string.Join("<br/>", errorMessages);
            TempData["ValidationErrors"] = System.Text.Json.JsonSerializer.Serialize(errors);
        }
    }
}
