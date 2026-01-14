using Microsoft.AspNetCore.Mvc;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.API.ViewComponents
{
    public class TrustScoreBadgeViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;

        public TrustScoreBadgeViewComponent(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync(decimal? trustScore)
        {
            if (!trustScore.HasValue)
                return Content(string.Empty);

            var level = trustScore.Value switch
            {
                >= 80 => "EXCELLENT",
                >= 60 => "GOOD",
                >= 40 => "NEUTRAL",
                _ => "LOW"
            };

            return View(new { TrustScore = trustScore.Value, Level = level });
        }
    }
}
