using SeamLessTodoAPI.DTOs;

namespace SeamLessTodoAPI.Model
{
    public class ToDo
    {
        public int Id { get; set; }
        public string TransID {  get; set; }
        public string Todo { get; set; }
        public bool Completed { get; set; }
        public int UserID { get; set; }
        public Category? Category { get; set; }
        public Priority Priority { get; set; } = Priority.Medium; // Default to 3
        public Location? Location { get; set; }
        public DateTime? DueDate { get; set; }
        public Weather? Weather { get; set; }

    }
    public enum Priority
    {
        High = 1,
        Average = 2,
        Medium = 3,
        MidLow = 4,
        Low = 5
    }
}
