namespace SeamLessTodoAPI.Model
{
    public class Category
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string ParentCategory { get; set; }
    }
}
