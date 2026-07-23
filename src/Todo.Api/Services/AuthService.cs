using Microsoft.AspNetCore.Identity;
using Todo.Api.Contracts.Auth;
using Todo.Api.Contracts.Users;
using Todo.Api.Models;
using Todo.Api.Repositories;

namespace Todo.Api.Services;

public sealed class AuthService(
    IUserRepository userRepository,
    IPasswordHasher<User> passwordHasher,
    ITokenService tokenService)
    : IAuthService
{
    public async Task<AuthResponse?> LoginAsync(
        LoginRequest request)
    {
        var normalizedEmail = request.Email
            .Trim()
            .ToLowerInvariant();

        var user = await userRepository.GetByEmailAsync(
            normalizedEmail);

        if (user is null)
        {
            return null;
        }

        var verificationResult =
            passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                request.Password);

        if (verificationResult ==
            PasswordVerificationResult.Failed)
        {
            return null;
        }

        var token = tokenService.Generate(user);

        return new AuthResponse
        {
            AccessToken = token.AccessToken,
            ExpiresAt = token.ExpiresAt,
            User = MapToResponse(user)
        };
    }

    private static UserResponse MapToResponse(User user)
    {
        return new UserResponse
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt
        };
    }
}