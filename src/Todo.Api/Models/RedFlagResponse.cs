namespace Todo.Api.Models;

public sealed class RedFlagResponse
{
    public string Prompt { get; init; } = string.Empty;

    public IReadOnlyCollection<RedFlagItem> Results { get; init; }
        = [];
}