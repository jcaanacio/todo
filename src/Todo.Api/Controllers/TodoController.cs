using Microsoft.AspNetCore.Mvc;

using Todo.Api.Services;

namespace Todo.Api.Controllers;

[ApiController]
[Route("api/todos")]
public class TodoController(ITodoService todoService) : ControllerBase
{
    // GET /api/todos
    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<TodoItem>>> GetAll()
    {
        var todos = await todoService.GetAllAsync();

        return Ok(todos);
    }

    // GET /api/todos/{id}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TodoItem>> GetById(Guid id)
    {
        var todo = await todoService.GetByIdAsync(id);

        if (todo is null)
        {
            return NotFound(new
            {
                message = $"Todo with ID '{id}' was not found."
            });
        }

        return Ok(todo);
    }
}