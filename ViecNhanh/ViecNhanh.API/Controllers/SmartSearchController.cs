using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ViecNhanh.Infrastructure.Persistence;
using ViecNhanh.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ViecNhanh.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SmartSearchController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly JobRepository _jobRepository;

        public SmartSearchController(AppDbContext context, JobRepository jobRepository)
        {
            _context = context;
            _jobRepository = jobRepository;
        }

        public class ApplySmartSearchRequest
        {
            public double Latitude { get; set; }
            public double Longitude { get; set; }
            public int RadiusKm { get; set; } = 5;
            public int Page { get; set; } = 1;
            public int PageSize { get; set; } = 50;
        }

        public class SmartJobResult
        {
            public ulong Id { get; set; }
            public string Title { get; set; } = "";
            public string? EmployerName { get; set; }
            public double? Latitude { get; set; }
            public double? Longitude { get; set; }
            public decimal? SalaryMin { get; set; }
            public decimal? SalaryMax { get; set; }
            public int SkillMatchPercentage { get; set; }
        }

        [HttpPost("apply")]
        public async Task<IActionResult> Apply([FromBody] ApplySmartSearchRequest req)
        {
            // Basic validation
            if (req.PageSize <= 0) req.PageSize = 50;
            if (req.Page <= 0) req.Page = 1;

            // Build base query (only OPEN jobs)
            var query = _context.Jobs
                .Where(j => j.Status == "OPEN")
                .Include(j => j.Employer)
                    .ThenInclude(e => e.EmployerProfileUser)
                .Include(j => j.Category)
                .AsQueryable();

            // Apply radius bounding box if location provided
            if (req.Latitude != 0 || req.Longitude != 0)
            {
                // Use same approximation as JobsMvcController: convert km to degrees
                var degreeRadius = req.RadiusKm / 111.0;
                var minLat = req.Latitude - degreeRadius;
                var maxLat = req.Latitude + degreeRadius;
                var minLng = req.Longitude - degreeRadius;
                var maxLng = req.Longitude + degreeRadius;

                query = query.Where(j => j.Location != null
                    && j.Location.Y >= minLat && j.Location.Y <= maxLat
                    && j.Location.X >= minLng && j.Location.X <= maxLng);
            }

            // Get total count before pagination
            var totalCount = await query.CountAsync();

            // Order by distance when location provided, otherwise by created date
            List<Domain.Entities.Job> jobs;
            if ((req.Latitude != 0 || req.Longitude != 0))
            {
                jobs = await query
                    .OrderBy(j => (j.Location!.Y - req.Latitude) * (j.Location.Y - req.Latitude)
                                + (j.Location.X - req.Longitude) * (j.Location.X - req.Longitude))
                    .Skip((req.Page - 1) * req.PageSize)
                    .Take(req.PageSize)
                    .ToListAsync();
            }
            else
            {
                jobs = await query
                    .OrderByDescending(j => j.CreatedAt)
                    .Skip((req.Page - 1) * req.PageSize)
                    .Take(req.PageSize)
                    .ToListAsync();
            }

            // Load seeker skills if authenticated
            List<ulong> seekerSkillIds = new();
            if (User?.Identity?.IsAuthenticated == true)
            {
                if (ulong.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var uid))
                {
                    seekerSkillIds = await _context.JobSeekerSkills
                        .Where(js => js.UserId == uid)
                        .Select(js => js.SkillId)
                        .ToListAsync();
                }
            }

            var results = new List<SmartJobResult>();

            foreach (var job in jobs)
            {
                // Load required skill ids
                var requiredSkillIds = await _context.JobRequiredSkills
                    .Where(jrs => jrs.JobId == job.Id)
                    .Select(jrs => jrs.SkillId)
                    .ToListAsync();

                int matchPct = 0;
                if (requiredSkillIds.Any())
                {
                    if (seekerSkillIds.Any())
                    {
                        var matched = seekerSkillIds.Intersect(requiredSkillIds).Count();
                        matchPct = (int)((double)matched / requiredSkillIds.Count * 100);
                    }
                    else
                    {
                        matchPct = 0;
                    }
                }

                results.Add(new SmartJobResult
                {
                    Id = job.Id,
                    Title = job.Title,
                    EmployerName = job.Employer?.EmployerProfileUser?.BusinessName ?? job.Employer?.DisplayName,
                    Latitude = job.Location?.Y,
                    Longitude = job.Location?.X,
                    SalaryMin = job.SalaryMin,
                    SalaryMax = job.SalaryMax,
                    SkillMatchPercentage = matchPct
                });
            }

            return Ok(new { items = results, totalCount = totalCount });
        }
    }
}
