using System.Security.Claims;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ViecNhanh.Application.Features.Applications;

namespace ViecNhanh.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "JOB_SEEKER")]
    public class ApplicationsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ApplicationsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<ActionResult<QuickApplyResponse>> QuickApply([FromBody] QuickApplyRequest request)
        {
            try
            {
                // Get the current user's ID from claims
                var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userIdClaim) || !ulong.TryParse(userIdClaim, out var seekerId))
                {
                    return Unauthorized(new { message = "Vui lòng ??ng nh?p ?? ?ng tuy?n" });
                }

                // Create the command with the authenticated user's ID
                var command = new QuickApplyCommand
                {
                    JobId = request.JobId,
                    SeekerId = seekerId,
                    SeekerNote = request.SeekerNote
                };

                var response = await _mediator.Send(command);
                return CreatedAtAction(nameof(QuickApply), new { id = response.ApplicationId }, response);
            }
            catch (ViecNhanh.Application.Common.Exceptions.NotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (System.InvalidOperationException ex)
            {
                // Translate error messages to Vietnamese
                var message = ex.Message switch
                {
                    "Invalid job seeker" => "Tài kho?n c?a b?n không ph?i là ng??i tìm vi?c",
                    "Job is not accepting applications" => "Công vi?c này không còn nh?n ?ng tuy?n",
                    "You have already applied to this job" => "B?n ?ã ?ng tuy?n công vi?c này r?i",
                    _ => ex.Message
                };
                return BadRequest(new { message });
            }
        }
    }

    /// <summary>
    /// Request model for the QuickApply endpoint (without SeekerId - it's taken from auth)
    /// </summary>
    public class QuickApplyRequest
    {
        public ulong JobId { get; set; }
        public string? SeekerNote { get; set; }
    }
}
