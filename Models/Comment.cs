namespace MovieSphere.Models
{
    public class Comment
    {
        public int Id { get; set; }
        public int MovieId { get; set; }
        public int UserId { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public Movie? Movie { get; set; }
        public ApplicationUser? User { get; set; }
    }
}