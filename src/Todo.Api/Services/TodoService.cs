using Todo.Api.Repositories;

namespace Todo.Api.Services;

public sealed class TodoService(
    ITodoRepository todoRepository)
    : ITodoService
{
    public Task<IReadOnlyCollection<TodoItem>> GetAllAsync()
    {
        return todoRepository.GetAllAsync();
    }

    public Task<TodoItem?> GetByIdAsync(Guid id)
    {
        return todoRepository.GetByIdAsync(id);
    }
}