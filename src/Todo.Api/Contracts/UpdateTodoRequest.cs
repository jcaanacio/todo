using System.ComponentModel.DataAnnotations;
using Todo.Api.Models;

namespace Todo.Api.Contracts;

public sealed class UpdateTodoRequest
{
    [Required]
    [StringLength(150, MinimumLength = 1)]
    public required string Title { get; init; }

    [StringLength(1000)]
    public string? Description { get; init; }

    public required TodoStatus Status { get; init; }

    public required TodoPriority Priority { get; init; }

    public DateTimeOffset? DueDate { get; init; }
}