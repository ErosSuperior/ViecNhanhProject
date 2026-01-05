using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViecNhanh.Application.Features.Applications.ApplyToJob;

namespace ViecNhanh.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ApplicationsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ApplicationsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Quick apply to a job
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "JOB_SEEKER")]
    [ProducesResponseType(typeof(ApplyToJobResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ApplyToJob([FromBody] ApplyToJobRequest request)
    {
        var seekerId = long.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
        var command = new ApplyToJobCommand(request.JobId, seekerId, request.Note);
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetApplication), new { id = result.ApplicationId }, result);
    }

    /// <summary>
    /// Get my applications
    /// </summary>
    [HttpGet("me")]
    [Authorize(Roles = "JOB_SEEKER")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyApplications([FromQuery] string? status, [FromQuery] int page = 1)
    {
        // Would use GetMyApplicationsQuery
        return Ok(new { items = new List<object>(), totalCount = 0 });
    }

    /// <summary>
    /// Get applications for a job
    /// </summary>
    [HttpGet("job/{jobId}")]
    [Authorize(Roles = "EMPLOYER")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetJobApplications(long jobId)
    {
        // Would use GetJobApplicationsQuery
        return Ok(new { items = new List<object>() });
    }

    /// <summary>
    /// Get application details
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetApplication(long id)
    {
        return Ok();
    }

    /// <summary>
    /// Accept an application
    /// </summary>
    [HttpPut("{id}/accept")]
    [Authorize(Roles = "EMPLOYER")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> AcceptApplication(long id, [FromBody] AcceptApplicationRequest request)
    {
        // Would use AcceptApplicationCommand
        return Ok(new { message = "Application accepted" });
    }

    /// <summary>
    /// Reject an application
    /// </summary>
    [HttpPut("{id}/reject")]
    [Authorize(Roles = "EMPLOYER")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> RejectApplication(long id, [FromBody] RejectApplicationRequest request)
    {
        return Ok();
    }

    /// <summary>
    /// Cancel own application
    /// </summary>
    [HttpPut("{id}/cancel")]
    [Authorize(Roles = "JOB_SEEKER")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> CancelApplication(long id)
    {
        return Ok();
    }

    /// <summary>
    /// Mark application as completed
    /// </summary>
    [HttpPut("{id}/complete")]
    [Authorize(Roles = "EMPLOYER")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> CompleteApplication(long id)
    {
        return Ok();
    }
}

public class ApplyToJobRequest
{
    public long JobId { get; set; }
    public string? Note { get; set; }
}

public class AcceptApplicationRequest
{
    public string? EmployerNote { get; set; }
}

public class RejectApplicationRequest
{
    public string? Reason { get; set; }
}

