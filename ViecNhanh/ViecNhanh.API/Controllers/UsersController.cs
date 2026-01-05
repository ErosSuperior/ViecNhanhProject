using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ViecNhanh.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    /// <summary>
    /// Get current user profile
    /// </summary>
    [HttpGet("me")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCurrentUser()
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        
        // Would use GetUserByIdQuery
        return Ok(new
        {
            id = userId,
            email = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value,
            role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value
        });
    }

    /// <summary>
    /// Update current user profile
    /// </summary>
    [HttpPut("me")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request)
    {
        // Would use UpdateProfileCommand
        return Ok();
    }

    /// <summary>
    /// Upload user avatar
    /// </summary>
    [HttpPut("me/avatar")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> UploadAvatar(IFormFile avatar)
    {
        // Would use UploadAvatarCommand
        return Ok(new { avatarUrl = "https://cdn.example.com/avatar.jpg" });
    }
}

public class UpdateProfileRequest
{
    public string? DisplayName { get; set; }
    public string? Phone { get; set; }
}

