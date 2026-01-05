using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ViecNhanh.API.Pages;

public class IndexModel : PageModel
{
    public IActionResult OnGet()
    {
        // Redirect to login if not authenticated
        if (!User.Identity?.IsAuthenticated ?? true)
        {
            return RedirectToPage("/Auth/Login");
        }

        // If authenticated, show home page
        return Page();
    }
}

