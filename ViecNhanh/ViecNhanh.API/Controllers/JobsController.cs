using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using ViecNhanh.Application.Features.Jobs;

namespace ViecNhanh.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public JobsController(IMediator mediator)
        {
            _mediator = mediator;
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
    }
}
