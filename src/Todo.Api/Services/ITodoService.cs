namespace Todo.Api.Services;

using Todo.Api.Contracts;

public interface ITodoService
{
    Task<IReadOnlyCollection<TodoItem>> GetAllAsync();

    Task<TodoItem?> GetByIdAsync(Guid id);

    Task<TodoItem> CreateAsync(CreateTodoRequest request);

    Task<TodoItem?> UpdateAsync(
        Guid id,
        UpdateTodoRequest request);

    Task<bool> DeleteAsync(Guid id);
}