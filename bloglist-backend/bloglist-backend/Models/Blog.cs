namespace bloglist_backend.Models
{
    public class Blog
    {
        public required int Id { get; set; }
        public required string Title { get; set; }
        public required string Author { get; set; }
        public required string Url { get; set; }
        public int Likes { get; set; } = 0;
    }
}
