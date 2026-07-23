using Todo.Api.Contracts.Users;
using Todo.Api.Services.Results;

namespace Todo.Api.Services;

public interface IUserService
{
    Task<UserResponse?> GetByIdAsync(Guid id);

    Task<CreateUserResult> CreateAsync(
        CreateUserRequest request);
}