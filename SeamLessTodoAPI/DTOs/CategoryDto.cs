namespace SeamLessTodoAPI.DTOs
{
    public class CategoryDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string ParentCategory { get; set; }
    }
}
