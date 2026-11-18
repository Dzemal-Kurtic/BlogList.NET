namespace bloglist_backend.DTO
{
    public class BlogResponseDTO
    {
        public required int Id { get; init; }
        public required string Title { get; init; }
        public required string Author { get; init; }
        public required string Url { get; init; }
        public int Likes { get; init; } = 0;
    }
}
