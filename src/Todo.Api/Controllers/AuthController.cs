using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Todo.Api.Contracts.Auth;
using Todo.Api.Contracts.Users;
using Todo.Api.Services;

namespace Todo.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(
    IAuthService authService,
    IUserService userService)
    : ControllerBase
{
    // POST /api/auth/login
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(
        [FromBody] LoginRequest request)
    {
        var result = await authService.LoginAsync(request);

        if (result is null)
        {
            return Unauthorized(new
            {
                message = "Invalid email or password."
            });
        }

        return Ok(result);
    }

    // GET /api/auth/me
    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UserResponse>> Me()
    {
        var userIdClaim = User.FindFirst(
            JwtRegisteredClaimNames.Sub);

        if (userIdClaim is null ||
            !Guid.TryParse(userIdClaim.Value, out var userId))
        {
            return Unauthorized(new
            {
                message = "The access token is invalid."
            });
        }

        var user = await userService.GetByIdAsync(userId);

        if (user is null)
        {
            return Unauthorized(new
            {
                message = "The authenticated user no longer exists."
            });
        }

        return Ok(user);
    }
}