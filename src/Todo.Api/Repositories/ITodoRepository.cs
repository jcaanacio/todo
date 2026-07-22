namespace Todo.Api.Repositories;

public interface ITodoRepository
{
    Task<IReadOnlyCollection<TodoItem>> GetAllAsync();

    Task<TodoItem?> GetByIdAsync(Guid id);

     Task<TodoItem> CreateAsync(TodoItem todo);

     Task<TodoItem> UpdateAsync(TodoItem todo);

     Task DeleteAsync(TodoItem todo);
}