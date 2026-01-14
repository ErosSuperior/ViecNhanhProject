using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using ViecNhanh.API.ViewModels.Shared;

namespace ViecNhanh.API.Controllers
{
    public class ErrorController : Controller
    {
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Index()
        {
            var requestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
            var exceptionHandlerPathFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
            
            var viewModel = new ErrorViewModel
            {
                RequestId = requestId,
                ErrorMessage = exceptionHandlerPathFeature?.Error?.Message
            };

            return View("Error/ErrorPage", viewModel);
        }

        public new IActionResult NotFound()
        {
            var viewModel = new ErrorViewModel
            {
                StatusCode = 404,
                ErrorMessage = "Trang bạn tìm kiếm không tồn tại."
            };

            return View(viewModel);
        }

        public IActionResult AccessDenied()
        {
            var viewModel = new ErrorViewModel
            {
                StatusCode = 403,
                ErrorMessage = "Bạn không có quyền truy cập trang này."
            };

            return View(viewModel);
        }
    }
}
