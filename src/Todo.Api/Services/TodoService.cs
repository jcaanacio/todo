using Todo.Api.Repositories;
using Todo.Api.Contracts;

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

    public async Task<TodoItem> CreateAsync(
        CreateTodoRequest request)
    {
        var now = DateTimeOffset.UtcNow;

        var todo = new TodoItem
        {
            Id = Guid.NewGuid(),
            Title = request.Title.Trim(),
            Description = string.IsNullOrWhiteSpace(
                request.Description)
                    ? null
                    : request.Description.Trim(),
            Status = TodoStatus.Pending,
            Priority = request.Priority,
            DueDate = request.DueDate,
            CreatedAt = now,
            UpdatedAt = now,
            CompletedAt = null
        };

        return await todoRepository.CreateAsync(todo);
    }


    public async Task<TodoItem?> UpdateAsync(
    Guid id,
    UpdateTodoRequest request)
    {
        var todo = await todoRepository.GetByIdAsync(id);

        if (todo is null)
        {
            return null;
        }

        var now = DateTimeOffset.UtcNow;
        var wasCompleted = todo.Status == TodoStatus.Completed;
        var willBeCompleted = request.Status == TodoStatus.Completed;

        todo.Title = request.Title.Trim();
        todo.Description = string.IsNullOrWhiteSpace(request.Description)
            ? null
            : request.Description.Trim();
        todo.Status = request.Status;
        todo.Priority = request.Priority;
        todo.DueDate = request.DueDate;
        todo.UpdatedAt = now;

        if (!wasCompleted && willBeCompleted)
        {
            todo.CompletedAt = now;
        }
        else if (!willBeCompleted)
        {
            todo.CompletedAt = null;
        }

        return await todoRepository.UpdateAsync(todo);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var todo = await todoRepository.GetByIdAsync(id);

        if (todo is null)
        {
            return false;
        }

        await todoRepository.DeleteAsync(todo);

        return true;
    }
}