using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace SeamLessTodoAPI.Model
{
    public class ExternalTodo
    {
        public int Id { get; set; }
        public string Todo {  get; set; }
        public bool Completed { get; set; }
        public int UserId { get; set; }
    }
    public class todoResponse
    {
        public List<ExternalTodo> Todos { get; set; }
    }
}
