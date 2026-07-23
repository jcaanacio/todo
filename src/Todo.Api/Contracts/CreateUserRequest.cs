using System.ComponentModel.DataAnnotations;

namespace Todo.Api.Contracts.Users;

public sealed class CreateUserRequest
{
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public required string FirstName { get; init; }

    [Required]
    [StringLength(100, MinimumLength = 1)]
    public required string LastName { get; init; }

    [Required]
    [EmailAddress]
    [StringLength(320)]
    public required string Email { get; init; }

    [Required]
    [StringLength(128, MinimumLength = 8)]
    public required string Password { get; init; }
}