using System.ComponentModel.DataAnnotations;

namespace TasKManagementAPI.DTOs
{
    public class LoginDto
    {
        [Required(ErrorMessage ="email is required")]
        [EmailAddress(ErrorMessage ="Invalid email format")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "password is required")]
        public string password { get; set; } = string.Empty;
    }
}
