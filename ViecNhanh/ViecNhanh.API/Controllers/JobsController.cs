using System;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ViecNhanh.Application.Features.Jobs;
using System.Security.Claims;
using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly AppDbContext _context;

        public JobsController(IMediator mediator, AppDbContext context)
        {
            _mediator = mediator;
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<SearchJobsResponse>> SearchJobs([FromQuery] SearchJobsQuery query)
        {
            var response = await _mediator.Send(query);
            return Ok(response);
        }

        [HttpGet("nearby")]
        public async Task<ActionResult<SearchJobsResponse>> SearchNearbyJobs(
            [FromQuery] double lat,
            [FromQuery] double lng,
            [FromQuery] double radius = 10,
            [FromQuery] ulong? categoryId = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            var query = new SearchJobsQuery
            {
                Latitude = lat,
                Longitude = lng,
                RadiusKm = radius,
                CategoryId = categoryId,
                Page = page,
                PageSize = pageSize
            };

            var response = await _mediator.Send(query);
            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<CreateJobResponse>> CreateJob([FromBody] CreateJobCommand command)
        {
            try
            {
                var response = await _mediator.Send(command);
                return CreatedAtAction(nameof(CreateJob), new { id = response.JobId }, response);
            }
            catch (System.InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("smartsearch/allowed")]
        public async Task<IActionResult> IsSmartSearchAllowed()
        {
            // Default: not allowed
            var result = new { allowed = false };

            if (User?.Identity?.IsAuthenticated != true)
                return Ok(result);

            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdClaim) || !ulong.TryParse(userIdClaim, out var userId))
                return Ok(result);

            // Check active subscription to plan id 4
            try
            {
                var now = DateTime.UtcNow;
                var hasActive = await _context.Subscriptions
                    .AnyAsync(s => s.UserId == userId && s.PlanId == 4 && s.Status == "ACTIVE" && (s.EndAt == null || s.EndAt > now));

                return Ok(new { allowed = hasActive });
            }
            catch (Exception)
            {
                // On error, don't grant access
                return Ok(result);
            }
        }
    }
}
