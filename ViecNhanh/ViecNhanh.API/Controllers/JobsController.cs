using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViecNhanh.Application.DTOs.Jobs;
using ViecNhanh.Application.Features.Jobs.CreateJob;
using ViecNhanh.Application.Features.Jobs.SearchJobs;
using ViecNhanh.Domain.Enums;

namespace ViecNhanh.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JobsController : ControllerBase
{
    private readonly IMediator _mediator;

    public JobsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Search jobs with filters
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(SearchJobsResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> SearchJobs(
        [FromQuery] string? keyword,
        [FromQuery] long? categoryId,
        [FromQuery] double? lat,
        [FromQuery] double? lng,
        [FromQuery] int? radius,
        [FromQuery] decimal? salaryMin,
        [FromQuery] JobType? jobType,
        [FromQuery] bool? isFlashJob,
        [FromQuery] bool? verifiedOnly,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var query = new SearchJobsQuery(
            keyword, categoryId, lat, lng, radius, salaryMin,
            jobType, isFlashJob, verifiedOnly, page, pageSize);
        
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Get jobs near current location
    /// </summary>
    [HttpGet("nearby")]
    [Authorize]
    [ProducesResponseType(typeof(List<JobDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetNearbyJobs(
        [FromQuery] double lat,
        [FromQuery] double lng,
        [FromQuery] int radius = 5)
    {
        // Would use GetNearbyJobsQuery
        return Ok(new List<JobDto>());
    }

    /// <summary>
    /// Get job details
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(JobDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetJobById(long id)
    {
        // Would use GetJobByIdQuery
        return Ok();
    }

    /// <summary>
    /// Post a new job
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "EMPLOYER")]
    [ProducesResponseType(typeof(CreateJobResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CreateJob([FromBody] CreateJobRequest request)
    {
        var userId = long.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
        var command = new CreateJobCommand(request, userId);
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetJobById), new { id = result.JobId }, result);
    }

    /// <summary>
    /// Post a flash job (urgent)
    /// </summary>
    [HttpPost("flash")]
    [Authorize(Roles = "EMPLOYER")]
    [ProducesResponseType(typeof(CreateJobResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateFlashJob([FromBody] CreateFlashJobRequest request)
    {
        // Would use CreateFlashJobCommand
        return CreatedAtAction(nameof(GetJobById), new { id = 0 }, new { message = "Flash job created" });
    }

    /// <summary>
    /// Update job
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "EMPLOYER")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateJob(long id, [FromBody] CreateJobRequest request)
    {
        return Ok();
    }

    /// <summary>
    /// Delete job
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "EMPLOYER,ADMIN")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteJob(long id)
    {
        return NoContent();
    }

    /// <summary>
    /// Close job manually
    /// </summary>
    [HttpPut("{id}/close")]
    [Authorize(Roles = "EMPLOYER")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> CloseJob(long id)
    {
        return Ok();
    }
}

public class CreateFlashJobRequest : CreateJobRequest
{
    public DateTime FlashDeadlineAt { get; set; }
}

