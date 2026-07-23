using Todo.Api.Contracts.Auth;

namespace Todo.Api.Services;

public interface IAuthService
{
    Task<AuthResponse?> LoginAsync(
        LoginRequest request);
}