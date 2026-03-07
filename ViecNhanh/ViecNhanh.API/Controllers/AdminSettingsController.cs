using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ViecNhanh.API.Controllers;

[Authorize(Roles = "ADMIN")]
[Route("admin/settings")]
public class AdminSettingsController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View("~/Views/Admin/SystemSettings.cshtml");
    }

    [HttpPost("save")]
    [ValidateAntiForgeryToken]
    public IActionResult Save()
    {
        TempData["SuccessMessage"] = "Settings saved successfully (demo mode - changes not persisted)";
        return RedirectToAction(nameof(Index));
    }
}
