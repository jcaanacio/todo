using Todo.Api.Contracts.Users;

namespace Todo.Api.Services.Results;

public enum CreateUserStatus
{
    Success,
    EmailAlreadyExists
}

public sealed record CreateUserResult(
    CreateUserStatus Status,
    UserResponse? User);