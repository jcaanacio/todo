

namespace Todo.Api.Services;

public interface ITodoService
{
    Task<IReadOnlyCollection<TodoItem>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<TodoItem?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}