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
}