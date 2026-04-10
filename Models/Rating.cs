//using System.ComponentModel.DataAnnotations;

//namespace MovieSphere.Models
//{
//    public class Rating
//    {
//        public int Id { get; set; }
//        public int MovieId { get; set; }
//        public int UserId { get; set; }
//        [Range(1, 10)]
//        public int Score { get; set; }
//        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

//        // Navigation
//        public Movie? Movie { get; set; }
//        public ApplicationUser? User { get; set; }
//    }
//}