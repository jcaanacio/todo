using Microsoft.AspNetCore.Identity;
using Todo.Api.Contracts.Users;
using Todo.Api.Models;
using Todo.Api.Repositories;
using Todo.Api.Services.Results;

namespace Todo.Api.Services;

public sealed class UserService(
    IUserRepository userRepository,
    IPasswordHasher<User> passwordHasher)
    : IUserService
{
    public async Task<UserResponse?> GetByIdAsync(Guid id)
    {
        var user = await userRepository.GetByIdAsync(id);

        return user is null
            ? null
            : MapToResponse(user);
    }

    public async Task<CreateUserResult> CreateAsync(
        CreateUserRequest request)
    {
        var normalizedEmail = NormalizeEmail(request.Email);

        var emailAlreadyExists =
            await userRepository.EmailExistsAsync(normalizedEmail);

        if (emailAlreadyExists)
        {
            return new CreateUserResult(
                CreateUserStatus.EmailAlreadyExists,
                null);
        }

        var now = DateTimeOffset.UtcNow;

        var user = new User
        {
            Id = Guid.NewGuid(),
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = normalizedEmail,
            PasswordHash = string.Empty,
            CreatedAt = now,
            UpdatedAt = now
        };

        user.PasswordHash = passwordHasher.HashPassword(
            user,
            request.Password);

        var createdUser =
            await userRepository.CreateAsync(user);

        return new CreateUserResult(
            CreateUserStatus.Success,
            MapToResponse(createdUser));
    }

    private static string NormalizeEmail(string email)
    {
        return email
            .Trim()
            .ToLowerInvariant();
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