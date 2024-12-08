using SeamLessTodoAPI.DTOs;
using SeamLessTodoAPI.Model;

namespace SeamLessTodoAPI.Services
{
    public interface ITodoService
    {
        Task<TodoCMResponse> AddTodoAsync(TodoDto todoDto);
        Task UpdateTodoAsync(int id, TodoDto todoDto);
        Task DeleteTodoAsync(int id);
        Task<List<TodoQueryDto>> SearchTodoAsync(string title, Priority? priority, DateTime? dueDate);
    }
}
