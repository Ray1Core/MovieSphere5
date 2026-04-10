using System.ComponentModel.DataAnnotations;

namespace MovieSphere.Models.ViewModels
{
    public class AdminUserEditViewModel
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = "User";
    }
}