using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ViecNhanh.Application.Interfaces.Services;
using ViecNhanh.Domain.Entities;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.API.Controllers
{
    [Route("admin/slidebar")]
    public class AdminSlidebarController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IFileStorageService _fileStorageService;

        public AdminSlidebarController(AppDbContext context, IFileStorageService fileStorageService)
        {
            _context = context;
            _fileStorageService = fileStorageService;
        }

        // GET: Admin/Slidebar
        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var banners = await _context.Slidebars.OrderBy(s => s.DisplayOrder).ToListAsync();
            return View("~/Views/Admin/SlidebarManagement.cshtml", banners);
        }

        // GET: Admin/Slidebar/Edit/5 or Admin/Slidebar/Edit (create)
        [HttpGet("Edit/{id?}")]
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null) return View("~/Views/Admin/SlidebarEdit.cshtml", new Slidebar { IsActive = true });
            var slide = await _context.Slidebars.FindAsync(id);
            if (slide == null) return NotFound();
            return View("~/Views/Admin/SlidebarEdit.cshtml", slide);
        }

        // POST: Admin/Slidebar/Edit/5 or Admin/Slidebar/Edit
        [HttpPost("Edit/{id?}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long? id, Slidebar model)
        {
            if (!ModelState.IsValid) return View("~/Views/Admin/SlidebarEdit.cshtml", model);
            if (id == null || id == 0)
            {
                model.CreatedAt = DateTime.Now;
                model.UpdatedAt = DateTime.Now;
                _context.Slidebars.Add(model);
            }
            else
            {
                var slide = await _context.Slidebars.FindAsync(id);
                if (slide == null) return NotFound();
                slide.Title = model.Title;
                slide.ImageUrl = model.ImageUrl;
                slide.LinkUrl = model.LinkUrl;
                slide.DisplayOrder = model.DisplayOrder;
                slide.IsActive = model.IsActive;
                slide.StartTime = model.StartTime;
                slide.EndTime = model.EndTime;
                slide.UpdatedAt = DateTime.Now;
            }
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // POST: Admin/Slidebar/UploadImage - Upload image to Cloudinary
        [HttpPost("UploadImage")]
        public async Task<IActionResult> UploadImage(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return Json(new { success = false, message = "Vui lòng ch?n file ?nh" });
            }

            // Validate file type
            var allowedTypes = new[] { "image/jpeg", "image/jpg", "image/png", "image/gif", "image/webp" };
            if (!allowedTypes.Contains(file.ContentType.ToLower()))
            {
                return Json(new { success = false, message = "Ch? ch?p nh?n file ?nh (jpg, png, gif, webp)" });
            }

            // Validate file size (max 5MB)
            if (file.Length > 5 * 1024 * 1024)
            {
                return Json(new { success = false, message = "File ?nh không ???c v??t quá 5MB" });
            }

            try
            {
                using var stream = file.OpenReadStream();
                var imageUrl = await _fileStorageService.UploadImageAsync(stream, file.FileName, "slidebars");

                if (string.IsNullOrEmpty(imageUrl))
                {
                    return Json(new { success = false, message = "Không th? t?i ?nh lên. Vui lòng th? l?i." });
                }

                return Json(new { success = true, imageUrl = imageUrl });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"L?i khi t?i ?nh: {ex.Message}" });
            }
        }

        // POST: Admin/Slidebar/Delete/5
        [HttpPost("Delete/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(long id)
        {
            var slide = await _context.Slidebars.FindAsync(id);
            if (slide != null)
            {
                // Try to delete the image from storage
                if (!string.IsNullOrEmpty(slide.ImageUrl))
                {
                    await _fileStorageService.DeleteFileAsync(slide.ImageUrl);
                }

                _context.Slidebars.Remove(slide);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }
    }
}
