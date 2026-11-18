namespace bloglist_backend.Models
{
    public class Blog
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public required string Author { get; set; }
        public required string Url { get; set; }
        public int Likes { get; set; }
        public ICollection<Comment>? Comments { get; set; }
        public ICollection<Tag>? Tags { get; set; }
    }
}
