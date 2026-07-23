using Microsoft.AspNetCore.Mvc;
using Todo.Api.Contracts.Users;
using Todo.Api.Services;
using Todo.Api.Services.Results;

namespace Todo.Api.Controllers;

[ApiController]
[Route("api/users")]
public sealed class UsersController(
    IUserService userService)
    : ControllerBase
{
    // GET /api/users/{id}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<UserResponse>> GetById(
        Guid id)
    {
        var user = await userService.GetByIdAsync(id);

        if (user is null)
        {
            return NotFound(new
            {
                message = $"User with ID '{id}' was not found."
            });
        }

        return Ok(user);
    }

    // POST /api/users
    [HttpPost]
    public async Task<ActionResult<UserResponse>> Create(
        [FromBody] CreateUserRequest request)
    {
        var result = await userService.CreateAsync(request);

        if (result.Status ==
            CreateUserStatus.EmailAlreadyExists)
        {
            return Conflict(new
            {
                message =
                    $"A user with email '{request.Email.Trim()}' already exists."
            });
        }

        var user = result.User!;

        return CreatedAtAction(
            nameof(GetById),
            new { id = user.Id },
            user);
    }
}