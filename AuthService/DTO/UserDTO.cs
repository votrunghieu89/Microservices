using System.ComponentModel.DataAnnotations;

namespace AuthService.DTO
{
    public class UserDTO
    {
        [Required(ErrorMessage = "UserId is required")]
        public string UserName { get; set; }
        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; }
    }
}
