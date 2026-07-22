using Microsoft.EntityFrameworkCore;
using Todo.Api.Data;

namespace Todo.Api.Repositories;

public sealed class TodoRepository(
    TodoDbContext dbContext)
    : ITodoRepository
{
    public async Task<IReadOnlyCollection<TodoItem>> GetAllAsync()
    {
        return await dbContext.Todos
            .AsNoTracking()
            .OrderByDescending(todo => todo.CreatedAt)
            .ToListAsync();
    }

    public async Task<TodoItem?> GetByIdAsync(Guid id)
    {
        return await dbContext.Todos
            .AsNoTracking()
            .FirstOrDefaultAsync(todo => todo.Id == id);
    }

    public async Task<TodoItem> CreateAsync(TodoItem todo)
    {
        dbContext.Todos.Add(todo);

        await dbContext.SaveChangesAsync();

        return todo;
    }

    public async Task<TodoItem> UpdateAsync(TodoItem todo)
    {
        dbContext.Todos.Update(todo);

        await dbContext.SaveChangesAsync();

        return todo;
    }

    public async Task DeleteAsync(TodoItem todo)
    {
        dbContext.Todos.Remove(todo);

        await dbContext.SaveChangesAsync();
    }
}