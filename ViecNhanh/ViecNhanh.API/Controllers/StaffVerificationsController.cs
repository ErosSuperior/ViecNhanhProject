using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using ViecNhanh.API.ViewModels.Staff;
using ViecNhanh.Domain.Entities;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.API.Controllers
{
    [Authorize(Roles = "STAFF,ADMIN")]
    [Route("staff/verifications")]
    public class StaffVerificationsController : Controller
    {
        private readonly AppDbContext _context;

        public StaffVerificationsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> IdentityVerifications()
        {
            var pending = await _context.CitizenIdentities
                .Where(c => c.VerificationStatus == "PENDING")
                .Include(c => c.User)
                .Include(c => c.CitizenIdentityDocuments)
                .OrderBy(c => c.CreatedAt) // Oldest first
                .ToListAsync();

            var items = pending.Select(c => new IdentityVerificationItemViewModel
            {
                Id = c.Id,
                UserId = c.UserId,
                UserName = c.User.DisplayName ?? c.User.Email,
                UserEmail = c.User.Email,
                FullName = c.FullName,
                CccdMasked = c.CccdMasked,
                CreatedAt = c.CreatedAt,
                WaitTime = GetWaitTime(c.CreatedAt),
                DocumentCount = c.CitizenIdentityDocuments.Count
            }).ToList();

            var viewModel = new IdentityVerificationQueueViewModel
            {
                PendingVerifications = items
            };

            return View("~/Views/Staff/IdentityVerifications.cshtml", viewModel);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> IdentityVerificationDetail(ulong id)
        {
            var identity = await _context.CitizenIdentities
                .Include(c => c.User)
                .Include(c => c.CitizenIdentityDocuments)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (identity == null)
                return NotFound();

            var viewModel = new IdentityVerificationDetailViewModel
            {
                Id = identity.Id,
                UserId = identity.UserId,
                UserName = identity.User.DisplayName ?? identity.User.Email,
                UserEmail = identity.User.Email,
                FullName = identity.FullName,
                DateOfBirth = identity.DateOfBirth,
                Gender = identity.Gender,
                Nationality = identity.Nationality,
                CccdMasked = identity.CccdMasked,
                PlaceOfOrigin = identity.PlaceOfOrigin,
                PlaceOfResidence = identity.PlaceOfResidence,
                IssueDate = identity.IssueDate,
                IssuePlace = identity.IssuePlace,
                CreatedAt = identity.CreatedAt,
                Documents = identity.CitizenIdentityDocuments.Select(d => new VerificationDocumentViewModel
                {
                    Id = d.Id,
                    DocumentType = d.DocumentType,
                    FileUrl = d.FileUrl,
                    CreatedAt = d.CreatedAt
                }).ToList()
            };

            return View("~/Views/Staff/IdentityVerificationDetail.cshtml", viewModel);
        }

        [HttpPost("{id}/Approve")]
        public async Task<IActionResult> ApproveIdentity(ulong id)
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var identity = await _context.CitizenIdentities
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (identity == null)
                return NotFound();

            identity.VerificationStatus = "APPROVED";
            identity.VerifiedBy = userId;
            identity.VerifiedAt = DateTime.UtcNow;
            identity.UpdatedAt = DateTime.UtcNow;

            identity.User.VerifiedBadge = true;
            identity.User.VerifiedAt = DateTime.UtcNow;

            // TODO: Create audit log
            // await _auditService.LogAsync("APPROVE_IDENTITY", "CITIZEN_IDENTITY", id);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đã phê duyệt xác minh danh tính thành công";
            return RedirectToAction("IdentityVerifications");
        }

        [HttpPost("{id}/Reject")]
        public async Task<IActionResult> RejectIdentity(ulong id, [FromForm] string reason)
        {
            var userId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var identity = await _context.CitizenIdentities
                .FirstOrDefaultAsync(c => c.Id == id);

            if (identity == null)
                return NotFound();

            identity.VerificationStatus = "REJECTED";
            identity.VerifiedBy = userId;
            identity.VerifiedAt = DateTime.UtcNow;
            identity.UpdatedAt = DateTime.UtcNow;

            // TODO: Store rejection reason in a separate table or field

            // TODO: Create audit log
            // await _auditService.LogAsync("REJECT_IDENTITY", "CITIZEN_IDENTITY", id, reason);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đã từ chối xác minh danh tính";
            return RedirectToAction("IdentityVerifications");
        }

        // Business Verifications
        [HttpGet("business")]
        public async Task<IActionResult> BusinessVerifications()
        {
            var pending = await _context.EmployerProfiles
                .Where(e => e.VerificationStatus == "PENDING")
                .Include(e => e.User)
                .OrderBy(e => e.CreatedAt)
                .ToListAsync();

            var items = pending.Select(e => new BusinessVerificationItemViewModel
            {
                UserId = e.UserId,
                BusinessName = e.BusinessName,
                BusinessType = e.BusinessType,
                EmployerLegalType = e.EmployerLegalType,
                TaxCodeMasked = e.TaxCodeMasked,
                BusinessRegNoMasked = e.BusinessRegNoMasked,
                CreatedAt = e.CreatedAt,
                WaitTime = GetWaitTime(e.CreatedAt)
            }).ToList();

            var viewModel = new BusinessVerificationQueueViewModel
            {
                PendingVerifications = items
            };

            return View("~/Views/Staff/BusinessVerifications.cshtml", viewModel);
        }

        [HttpGet("business/{userId}")]
        public async Task<IActionResult> BusinessVerificationDetail(ulong userId)
        {
            var profile = await _context.EmployerProfiles
                .Include(e => e.User)
                .FirstOrDefaultAsync(e => e.UserId == userId);

            if (profile == null)
                return NotFound();

            var viewModel = new BusinessVerificationDetailViewModel
            {
                UserId = profile.UserId,
                BusinessName = profile.BusinessName,
                BusinessType = profile.BusinessType,
                BusinessPhone = profile.BusinessPhone,
                BusinessEmail = profile.BusinessEmail,
                EmployerLegalType = profile.EmployerLegalType,
                TaxCodeMasked = profile.TaxCodeMasked,
                BusinessRegNoMasked = profile.BusinessRegNoMasked,
                AddressText = profile.AddressText,
                CreatedAt = profile.CreatedAt,
                Documents = new List<VerificationDocumentViewModel>() // Empty list - no documents table yet
            };

            return View("~/Views/Staff/BusinessVerificationDetail.cshtml", viewModel);
        }

        [HttpPost("business/{userId}/approve")]
        public async Task<IActionResult> ApproveBusiness(ulong userId)
        {
            var staffId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var profile = await _context.EmployerProfiles
                .Include(e => e.User)
                .FirstOrDefaultAsync(e => e.UserId == userId);

            if (profile == null)
                return NotFound();

            profile.VerificationStatus = "APPROVED";
            profile.VerifiedBy = staffId;
            profile.VerifiedAt = DateTime.UtcNow;
            profile.UpdatedAt = DateTime.UtcNow;

            profile.User.VerifiedBadge = true;
            profile.User.VerifiedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đã phê duyệt xác minh doanh nghiệp thành công";
            return RedirectToAction("BusinessVerifications");
        }

        [HttpPost("business/{userId}/reject")]
        public async Task<IActionResult> RejectBusiness(ulong userId, [FromForm] string reason)
        {
            var staffId = ulong.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var profile = await _context.EmployerProfiles
                .FirstOrDefaultAsync(e => e.UserId == userId);

            if (profile == null)
                return NotFound();

            profile.VerificationStatus = "REJECTED";
            profile.VerifiedBy = staffId;
            profile.VerifiedAt = DateTime.UtcNow;
            profile.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đã từ chối xác minh doanh nghiệp";
            return RedirectToAction("BusinessVerifications");
        }

        private string GetWaitTime(DateTime createdAt)
        {
            var timeSpan = DateTime.UtcNow - createdAt;
            if (timeSpan.TotalDays >= 1)
                return $"{(int)timeSpan.TotalDays} ngày";
            if (timeSpan.TotalHours >= 1)
                return $"{(int)timeSpan.TotalHours} giờ";
            return $"{(int)timeSpan.TotalMinutes} phút";
        }
    }
}
