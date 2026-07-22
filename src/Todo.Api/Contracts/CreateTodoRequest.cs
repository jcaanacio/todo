using System.ComponentModel.DataAnnotations;

namespace Todo.Api.Contracts;

public sealed class CreateTodoRequest
{
    [Required]
    [StringLength(150, MinimumLength = 1)]
    public string Title { get; init; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; init; }

    public TodoPriority Priority { get; init; }
        = TodoPriority.Medium;

    public DateTimeOffset? DueDate { get; init; }
}