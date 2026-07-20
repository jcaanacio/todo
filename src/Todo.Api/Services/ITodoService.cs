namespace Todo.Api.Services;

public interface ITodoService
{
    Task<IReadOnlyCollection<TodoItem>> GetAllAsync();

    Task<TodoItem?> GetByIdAsync(Guid id);
}