namespace EchoVox.Models
{
    public class Post
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string Subreddit { get; set; } = "";
        public string Title { get; set; } = "";
        public string? Content { get; set; }
        public string? ImageUrl { get; set; }
        public string Badge { get; set; } = "";
        public int Upvotes { get; set; }
        public int Comments { get; set; }
        public DateTime PostedAt { get; set; }
    }
}