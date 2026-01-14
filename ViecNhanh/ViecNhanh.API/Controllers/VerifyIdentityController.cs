using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using ViecNhanh.API.ViewModels.Profile;
using ViecNhanh.Domain.Entities;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.API.Controllers
{
    [Authorize]
    public class VerifyIdentityController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public VerifyIdentityController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? step = 1)
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            
            // Check if user already has a verification
            var existing = await _context.CitizenIdentities
                .FirstOrDefaultAsync(ci => ci.UserId == userId);

            var viewModel = new VerifyIdentityViewModel
            {
                CurrentStep = step ?? 1,
                TotalSteps = 5
            };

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
                    CccdFrontUrl = documents.FirstOrDefault(d => d.DocumentType == "CCCD_FRONT")?.FileUrl,
                    CccdBackUrl = documents.FirstOrDefault(d => d.DocumentType == "CCCD_BACK")?.FileUrl,
                    PortraitUrl = documents.FirstOrDefault(d => d.DocumentType == "PORTRAIT")?.FileUrl,
                    SelfieUrl = documents.FirstOrDefault(d => d.DocumentType == "SELFIE")?.FileUrl
                };
                
                // If status is PENDING or APPROVED, show status page (step 5)
                if (existing.VerificationStatus == "PENDING" || existing.VerificationStatus == "APPROVED" || existing.VerificationStatus == "REJECTED")
                {
                    viewModel.CurrentStep = 5;
                }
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

            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var uploadsPath = Path.Combine(_environment.WebRootPath, "uploads", "documents", userId.ToString());
            Directory.CreateDirectory(uploadsPath);

            var fileName = $"{documentType}_{DateTime.UtcNow:yyyyMMddHHmmss}{extension}";
            var filePath = Path.Combine(uploadsPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var fileUrl = $"/uploads/documents/{userId}/{fileName}";

            // Store in session or temp storage for step 3
            HttpContext.Session.SetString($"doc_{documentType}", fileUrl);

            return Json(new { success = true, url = fileUrl, documentType = documentType });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitVerification(IdentityInfoViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return RedirectToAction("Index", new { step = 3 });
            }

            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            
            // Check if already exists
            var existing = await _context.CitizenIdentities
                .FirstOrDefaultAsync(ci => ci.UserId == userId);
            
            if (existing != null && existing.VerificationStatus == "PENDING")
            {
                TempData["ErrorMessage"] = "Bạn đã có yêu cầu xác minh đang chờ duyệt";
                return RedirectToAction("Index", new { step = 5 });
            }

            // Get uploaded files from session
            var cccdFrontUrl = HttpContext.Session.GetString("doc_CCCD_FRONT");
            var cccdBackUrl = HttpContext.Session.GetString("doc_CCCD_BACK");
            var portraitUrl = HttpContext.Session.GetString("doc_PORTRAIT");
            var selfieUrl = HttpContext.Session.GetString("doc_SELFIE");

            if (string.IsNullOrEmpty(cccdFrontUrl) || string.IsNullOrEmpty(cccdBackUrl) || 
                string.IsNullOrEmpty(portraitUrl) || string.IsNullOrEmpty(selfieUrl))
            {
                TempData["ErrorMessage"] = "Vui lòng upload đầy đủ 4 ảnh";
                return RedirectToAction("Index", new { step = 2 });
            }

            // Hash CCCD number
            var cccdHash = ComputeSha256Hash(model.CccdNumber);
            var cccdMasked = MaskCccdNumber(model.CccdNumber);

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
                ("CCCD_FRONT", cccdFrontUrl),
                ("CCCD_BACK", cccdBackUrl),
                ("PORTRAIT", portraitUrl),
                ("SELFIE", selfieUrl)
            };

            foreach (var (docType, url) in documentTypes)
            {
                var existingDoc = await _context.CitizenIdentityDocuments
                    .FirstOrDefaultAsync(d => d.CitizenIdentityId == identity.Id && d.DocumentType == docType);
                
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
            HttpContext.Session.Remove("doc_CCCD_FRONT");
            HttpContext.Session.Remove("doc_CCCD_BACK");
            HttpContext.Session.Remove("doc_PORTRAIT");
            HttpContext.Session.Remove("doc_SELFIE");

            TempData["SuccessMessage"] = "Đã gửi yêu cầu xác minh thành công. Vui lòng chờ duyệt.";
            return RedirectToAction("Index", new { step = 5 });
        }

        private string ComputeSha256Hash(string input)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(input);
                var hash = sha256.ComputeHash(bytes);
                return Convert.ToHexString(hash).ToLowerInvariant();
            }
        }

        private string MaskCccdNumber(string cccd)
        {
            if (string.IsNullOrEmpty(cccd) || cccd.Length < 6)
                return cccd;
            
            return cccd.Substring(0, 3) + "***" + cccd.Substring(cccd.Length - 3);
        }
    }
}
