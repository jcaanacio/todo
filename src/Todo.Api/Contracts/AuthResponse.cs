using Todo.Api.Contracts.Users;

namespace Todo.Api.Contracts.Auth;

public sealed class AuthResponse
{
    public required string AccessToken { get; init; }

    public string TokenType { get; init; } = "Bearer";

    public DateTimeOffset ExpiresAt { get; init; }

    public required UserResponse User { get; init; }
}