using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using ViecNhanh.Application.Features.Applications;

namespace ViecNhanh.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApplicationsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ApplicationsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<ActionResult<QuickApplyResponse>> QuickApply([FromBody] QuickApplyCommand command)
        {
            try
            {
                var response = await _mediator.Send(command);
                return CreatedAtAction(nameof(QuickApply), new { id = response.ApplicationId }, response);
            }
            catch (ViecNhanh.Application.Common.Exceptions.NotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (System.InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
