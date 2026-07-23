namespace Todo.Api.Services.Results;

public sealed record JwtTokenResult(
    string AccessToken,
    DateTimeOffset ExpiresAt);