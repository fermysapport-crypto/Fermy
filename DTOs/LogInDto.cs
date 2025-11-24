using System.ComponentModel.DataAnnotations;

namespace Fermy_BackEnd.DTOs
{
    public class LogInDto
    {
        [Required(ErrorMessage = "Email address is required.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        public string Password { get; set; }
        public bool RememberMe { get; set; }
    }
}
