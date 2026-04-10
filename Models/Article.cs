using System.ComponentModel.DataAnnotations;

namespace MovieSphere.Models
{
    public class Article
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        [StringLength(50)]
        public string ArticleType { get; set; } = "News";

        [StringLength(100)]
        public string Author { get; set; } = "MovieSphere Team";

        public string? ImagePath { get; set; }
        public bool IsPublished { get; set; } = true;
        public DateTime PublishedAt { get; set; } = DateTime.UtcNow;
    }
}