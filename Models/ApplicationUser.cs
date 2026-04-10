using Microsoft.AspNetCore.Identity;

namespace MovieSphere.Models
{
    public class ApplicationUser : IdentityUser<int>
    {
        public string FullName { get; set; } = string.Empty;
        public string? ProfileImagePath { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
        public ICollection<ActivityLog> ActivityLogs { get; set; } = new List<ActivityLog>();

        // Ratings is commented out (disabled feature)
        // public ICollection<Rating> Ratings { get; set; } = new List<Rating>();
    }
}