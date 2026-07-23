using System.ComponentModel.DataAnnotations;

namespace Todo.Api.Contracts.Auth;

public sealed class LoginRequest
{
    [Required]
    [EmailAddress]
    [StringLength(320)]
    public required string Email { get; init; }

    [Required]
    public required string Password { get; init; }
}