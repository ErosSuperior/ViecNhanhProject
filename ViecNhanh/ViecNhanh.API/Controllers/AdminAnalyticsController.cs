using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ViecNhanh.API.Controllers;

[Authorize(Roles = "ADMIN")]
[Route("admin/analytics")]
public class AdminAnalyticsController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View("Admin/DeepAnalytics");
    }
}
