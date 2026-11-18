namespace bloglist_backend.Models
{
    public class Comment
    {
        public int Id { get; set; }
        public required string Text { get; set; }
        public int BlogId { get; set; }
        public Blog? Blog { get; set; }
    }
}
