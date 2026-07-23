using Microsoft.AspNetCore.Mvc;

using Todo.Api.Services;
using Todo.Api.Contracts;
using Microsoft.AspNetCore.Authorization;

namespace Todo.Api.Controllers;
[Authorize]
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

    // POST /api/todos
    [HttpPost]
    public async Task<ActionResult<TodoItem>> Create(
        [FromBody] CreateTodoRequest request)
    {
        var todo = await todoService.CreateAsync(request);

        return CreatedAtAction(
            nameof(GetById),
            new { id = todo.Id },
            todo);
    }

    // PUT /api/todos/{id}
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<TodoItem>> Update(
        Guid id,
        [FromBody] UpdateTodoRequest request)
    {
        var todo = await todoService.UpdateAsync(id, request);

        if (todo is null)
        {
            return NotFound(new
            {
                message = $"Todo with ID '{id}' was not found."
            });
        }

        return Ok(todo);
    }


    // DELETE /api/todos/{id}
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await todoService.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound(new
            {
                message = $"Todo with ID '{id}' was not found."
            });
        }

        return NoContent();
    }
}