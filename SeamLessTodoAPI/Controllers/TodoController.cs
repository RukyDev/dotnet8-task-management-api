using Microsoft.AspNetCore.Mvc;
using SeamLessTodoAPI.DTOs;
using SeamLessTodoAPI.Model;
using SeamLessTodoAPI.Services;

namespace SeamLessTodoAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoController : ControllerBase
    {
        private readonly ITodoService _todoService;
        private readonly ILogger<TodoController> _logger;

        public TodoController(ITodoService todoService, ILogger<TodoController> logger)
        {
            _todoService = todoService;
            _logger = logger;
        }

        // Create a To-Do
        [HttpPost("CreateTodo")]
        public async Task<IActionResult> CreateTodoAsync([FromBody] TodoDto todoDto)
        {
            try
            {
                var response = await _todoService.AddTodoAsync(todoDto);
                if (response.code == ResponseCode.Ok)
                {
                    return Ok(response);
                }

                return BadRequest(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating a To-Do item.");
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        // Update a To-Do
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateTodoAsync(int id, [FromBody] TodoDto todoDto)
        {
            try
            {
                await _todoService.UpdateTodoAsync(id, todoDto);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating To-Do item with ID: {Id}", id);
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        // Delete a To-Do
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteTodoAsync(int id)
        {
            try
            {
                await _todoService.DeleteTodoAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting To-Do item with ID: {Id}", id);
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        // Search To-Do items
        [HttpGet("search")]
        public async Task<IActionResult> SearchTodosAsync([FromQuery] string? title, [FromQuery] Priority? priority, [FromQuery] DateTime? dueDate)
        {
            try
            {
                var todos = await _todoService.SearchTodoAsync(title, priority, dueDate);
                return Ok(todos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while searching To-Do items.");
                return StatusCode(500, "An unexpected error occurred.");
            }
        }
    }
}
