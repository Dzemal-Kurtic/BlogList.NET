namespace bloglist_backend.Models
{
    public class Tag
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public ICollection<Blog>? Blogs { get; set; }
    }
}
