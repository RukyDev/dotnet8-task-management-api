using SeamLessTodoAPI.Model;

namespace SeamLessTodoAPI.DTOs
{
    public class TodoDto
    {
        public string Todo { get; set; }
        public bool Completed { get; set; }
        public int UserID { get; set; }
        public CategoryDto? Category { get; set; }
        public Priority Priority { get; set; }
        public LocationDto? Location { get; set; }
        public DateTime? DueDate { get; set; }
      
    }
    public class TodoQueryDto
    {
        public string Todo { get; set; }
        public bool Completed { get; set; }
        public int UserID { get; set; }
        public CategoryDto? Category { get; set; }
        public Priority Priority { get; set; }
        public LocationDto? Location { get; set; }
        public DateTime? DueDate { get; set; }
        public WeatherDto? Weather { get; set; } // If location is set
    }
}
