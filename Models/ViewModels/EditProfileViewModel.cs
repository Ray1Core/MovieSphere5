using System.ComponentModel.DataAnnotations;

namespace MovieSphere.Models.ViewModels
{
    public class EditProfileViewModel
    {
        [Required]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Profile Picture")]
        public IFormFile? ProfileImage { get; set; }
    }
}