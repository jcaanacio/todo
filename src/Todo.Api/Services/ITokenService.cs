using Todo.Api.Models;
using Todo.Api.Services.Results;

namespace Todo.Api.Services;

public interface ITokenService
{
    JwtTokenResult Generate(User user);
}