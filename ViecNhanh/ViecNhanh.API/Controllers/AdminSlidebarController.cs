using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ViecNhanh.Domain.Entities;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.API.Controllers
{
    [Route("admin/slidebar")]
    public class AdminSlidebarController : Controller
    {
        private readonly AppDbContext _context;
        public AdminSlidebarController(AppDbContext context)
        {
            _context = context;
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

        // POST: Admin/Slidebar/Delete/5
        [HttpPost("Delete/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(long id)
        {
            var slide = await _context.Slidebars.FindAsync(id);
            if (slide != null)
            {
                _context.Slidebars.Remove(slide);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }
    }
}
