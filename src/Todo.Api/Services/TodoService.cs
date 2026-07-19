

namespace Todo.Api.Services;

public sealed class TodoService : ITodoService
{
    private readonly List<TodoItem> _todos =
    [
        new TodoItem
        {
            Id = Guid.Parse("4b11a74d-6f57-4d78-91fc-d1dfdcd7af01"),
            Title = "Learn ASP.NET Core",
            Description = "Create a Todo API using controllers and services.",
            Status = TodoStatus.InProgress,
            Priority = TodoPriority.High,
            DueDate = DateTimeOffset.UtcNow.AddDays(3),
            CreatedAt = DateTimeOffset.UtcNow.AddDays(-1),
            UpdatedAt = DateTimeOffset.UtcNow,
            CompletedAt = null
        },
        new TodoItem
        {
            Id = Guid.Parse("4b11a74d-6f57-4d78-91fc-d1dfdcd7af02"),
            Title = "Set up MSSQL",
            Description = "Run SQL Server using Docker Compose.",
            Status = TodoStatus.Pending,
            Priority = TodoPriority.Medium,
            DueDate = DateTimeOffset.UtcNow.AddDays(5),
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow,
            CompletedAt = null
        }
    ];

    public Task<IReadOnlyCollection<TodoItem>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        IReadOnlyCollection<TodoItem> result = _todos
            .OrderByDescending(todo => todo.CreatedAt)
            .ToList();

        return Task.FromResult(result);
    }

    public Task<TodoItem?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var todo = _todos.FirstOrDefault(todo => todo.Id == id);

        return Task.FromResult(todo);
    }
}