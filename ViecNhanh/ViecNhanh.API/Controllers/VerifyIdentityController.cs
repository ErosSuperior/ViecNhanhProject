using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;
using System.Security.Claims;
using ViecNhanh.API.ViewModels.Profile;
using ViecNhanh.Application.Interfaces.Services;
using ViecNhanh.Domain.Entities;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.API.Controllers
{
    [Authorize]
    public class VerifyIdentityController : Controller
    {
        private const string DocTypeCccdFront = "CCCD_FRONT";
        private const string DocTypeCccdBack = "CCCD_BACK";
        private const string DocTypePortrait = "PORTRAIT";
        private const string DocTypeSelfie = "LIVE_SELFIE";
        private const string LegacyDocTypeSelfie = "SELFIE";

        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly ISensitiveDataHasher _sensitiveDataHasher;
        private readonly IFileStorageService _fileStorage;
        private readonly ILogger<VerifyIdentityController> _logger;

        public VerifyIdentityController(
            AppDbContext context, 
            IWebHostEnvironment environment,
            ISensitiveDataHasher sensitiveDataHasher,
            IFileStorageService fileStorage,
            ILogger<VerifyIdentityController> logger)
        {
            _context = context;
            _environment = environment;
            _sensitiveDataHasher = sensitiveDataHasher;
            _fileStorage = fileStorage;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? step = 1)
        {
            if (!TryGetCurrentUserId(out var userId))
            {
                return RedirectToAction("Login", "Auth");
            }

            var viewModel = new VerifyIdentityViewModel
            {
                CurrentStep = step ?? 1,
                TotalSteps = 5
            };

            try
            {
                // Check if user already has a verification
                var existing = await _context.CitizenIdentities
                    .FirstOrDefaultAsync(ci => ci.UserId == userId);

                if (existing != null)
                {
                    viewModel.VerificationStatus = existing.VerificationStatus;
                    viewModel.CitizenIdentityId = existing.Id;

                    // Load documents
                    var documents = await _context.CitizenIdentityDocuments
                        .Where(d => d.CitizenIdentityId == existing.Id)
                        .ToListAsync();

                    viewModel.FileUploads = new FileUploadsViewModel
                    {
                        CccdFrontUrl = documents.FirstOrDefault(d => d.DocumentType == DocTypeCccdFront)?.FileUrl,
                        CccdBackUrl = documents.FirstOrDefault(d => d.DocumentType == DocTypeCccdBack)?.FileUrl,
                        PortraitUrl = documents.FirstOrDefault(d => d.DocumentType == DocTypePortrait)?.FileUrl,
                        SelfieUrl = documents.FirstOrDefault(d => d.DocumentType == DocTypeSelfie || d.DocumentType == LegacyDocTypeSelfie)?.FileUrl
                    };

                    // If status is PENDING or APPROVED, show status page (step 5)
                    if (existing.VerificationStatus == "PENDING" || existing.VerificationStatus == "APPROVED" || existing.VerificationStatus == "REJECTED")
                    {
                        viewModel.CurrentStep = 5;
                    }
                }
            }
            catch (Exception ex) when (ex is DbException || ex is DbUpdateException || ex is InvalidOperationException)
            {
                _logger.LogError(ex, "Failed to load identity verification for user {UserId}", userId);
                TempData["ErrorMessage"] = "Tính năng xác minh danh tính đang tạm thời gián đoạn. Vui lòng thử lại sau.";
                return RedirectToAction("Index", "Profile", new { tab = "basic" });
            }

            return View("Seeker/VerifyIdentity", viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> UploadDocument(string documentType, IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new { success = false, message = "Vui lòng chọn file" });
            }

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            
            if (!allowedExtensions.Contains(extension))
            {
                return BadRequest(new { success = false, message = "Chỉ chấp nhận file ảnh (jpg, jpeg, png)" });
            }

            if (file.Length > 5 * 1024 * 1024) // 5MB
            {
                return BadRequest(new { success = false, message = "File không được vượt quá 5MB" });
            }

            try
            {
                if (!TryGetCurrentUserId(out var userId))
                {
                    return Unauthorized(new { success = false, message = "Phiên đăng nhập không hợp lệ. Vui lòng đăng nhập lại." });
                }

                documentType = NormalizeDocumentType(documentType);
                if (string.IsNullOrEmpty(documentType))
                {
                    return BadRequest(new { success = false, message = "Loại tài liệu không hợp lệ" });
                }
                
                // Upload using FileStorageService (Cloudinary with local fallback)
                var fileName = $"{documentType}_{DateTime.UtcNow:yyyyMMddHHmmss}{extension}";
                string fileUrl;
                
                using (var stream = file.OpenReadStream())
                {
                    fileUrl = await _fileStorage.UploadImageAsync(stream, fileName, $"documents/{userId}");
                }

                // Store in session or temp storage for step 3
                HttpContext.Session.SetString($"doc_{documentType}", fileUrl);

                return Json(new { success = true, url = fileUrl, documentType = documentType });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Lỗi khi upload tài liệu: {ex.Message}" });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitVerification(IdentityInfoViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return RedirectToAction("Index", new { step = 3 });
            }

            if (!TryGetCurrentUserId(out var userId))
            {
                return RedirectToAction("Login", "Auth");
            }
            
            try
            {
                // Check if already exists
                var existing = await _context.CitizenIdentities
                    .FirstOrDefaultAsync(ci => ci.UserId == userId);
            
                if (existing != null && existing.VerificationStatus == "PENDING")
                {
                    TempData["ErrorMessage"] = "Bạn đã có yêu cầu xác minh đang chờ duyệt";
                    return RedirectToAction("Index", new { step = 5 });
                }

                // Get uploaded files from session
                var cccdFrontUrl = HttpContext.Session.GetString($"doc_{DocTypeCccdFront}");
                var cccdBackUrl = HttpContext.Session.GetString($"doc_{DocTypeCccdBack}");
                var portraitUrl = HttpContext.Session.GetString($"doc_{DocTypePortrait}");
                var selfieUrl = HttpContext.Session.GetString($"doc_{DocTypeSelfie}")
                    ?? HttpContext.Session.GetString($"doc_{LegacyDocTypeSelfie}");

                if (string.IsNullOrEmpty(cccdFrontUrl) || string.IsNullOrEmpty(cccdBackUrl) || 
                    string.IsNullOrEmpty(portraitUrl) || string.IsNullOrEmpty(selfieUrl))
                {
                    TempData["ErrorMessage"] = "Vui lòng upload đầy đủ 4 ảnh";
                    return RedirectToAction("Index", new { step = 2 });
                }

                // Hash CCCD number using centralized service
                var cccdHash = _sensitiveDataHasher.Hash(model.CccdNumber);
                var cccdMasked = _sensitiveDataHasher.MaskCccd(model.CccdNumber);

                // Create or update citizen identity
                CitizenIdentity identity;
                if (existing != null)
                {
                    identity = existing;
                }
                else
                {
                    identity = new CitizenIdentity
                    {
                        UserId = userId,
                        CccdHash = cccdHash,
                        CccdMasked = cccdMasked
                    };
                    _context.CitizenIdentities.Add(identity);
                }

                identity.FullName = model.FullName;
                identity.DateOfBirth = model.DateOfBirth;
                identity.Gender = model.Gender;
                identity.Nationality = model.Nationality;
                identity.PlaceOfOrigin = model.PlaceOfOrigin;
                identity.PlaceOfResidence = model.PlaceOfResidence;
                identity.IssueDate = model.IssueDate;
                identity.IssuePlace = model.IssuePlace;
                identity.VerificationStatus = "PENDING";
                identity.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                // Create or update documents
                var documentTypes = new[]
                {
                    (DocTypeCccdFront, cccdFrontUrl),
                    (DocTypeCccdBack, cccdBackUrl),
                    (DocTypePortrait, portraitUrl),
                    (DocTypeSelfie, selfieUrl)
                };

                foreach (var (docType, url) in documentTypes)
                {
                    var existingDoc = await _context.CitizenIdentityDocuments
                        .FirstOrDefaultAsync(d => d.CitizenIdentityId == identity.Id && d.DocumentType == docType);

                    if (existingDoc == null && docType == DocTypeSelfie)
                    {
                        existingDoc = await _context.CitizenIdentityDocuments
                            .FirstOrDefaultAsync(d => d.CitizenIdentityId == identity.Id && d.DocumentType == LegacyDocTypeSelfie);
                    }
                    
                    if (existingDoc != null)
                    {
                        existingDoc.FileUrl = url;
                    }
                    else
                    {
                        _context.CitizenIdentityDocuments.Add(new CitizenIdentityDocument
                        {
                            CitizenIdentityId = identity.Id,
                            DocumentType = docType,
                            FileUrl = url
                        });
                    }
                }

                await _context.SaveChangesAsync();

                // Clear session
                HttpContext.Session.Remove($"doc_{DocTypeCccdFront}");
                HttpContext.Session.Remove($"doc_{DocTypeCccdBack}");
                HttpContext.Session.Remove($"doc_{DocTypePortrait}");
                HttpContext.Session.Remove($"doc_{DocTypeSelfie}");
                HttpContext.Session.Remove($"doc_{LegacyDocTypeSelfie}");

                TempData["SuccessMessage"] = "Đã gửi yêu cầu xác minh thành công. Vui lòng chờ duyệt.";
                return RedirectToAction("Index", new { step = 5 });
            }
            catch (Exception ex) when (ex is DbException || ex is DbUpdateException || ex is InvalidOperationException)
            {
                _logger.LogError(ex, "Failed to submit identity verification for user {UserId}", userId);
                TempData["ErrorMessage"] = "Không thể gửi yêu cầu xác minh lúc này. Vui lòng thử lại sau.";
                return RedirectToAction("Index", new { step = 1 });
            }
        }

        private bool TryGetCurrentUserId(out ulong userId)
        {
            userId = 0;
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return !string.IsNullOrWhiteSpace(userIdClaim) && ulong.TryParse(userIdClaim, out userId);
        }

        private static string NormalizeDocumentType(string? rawType)
        {
            return rawType?.Trim().ToUpperInvariant() switch
            {
                DocTypeCccdFront => DocTypeCccdFront,
                DocTypeCccdBack => DocTypeCccdBack,
                DocTypePortrait => DocTypePortrait,
                DocTypeSelfie => DocTypeSelfie,
                LegacyDocTypeSelfie => DocTypeSelfie,
                _ => string.Empty
            };
        }
    }
}
