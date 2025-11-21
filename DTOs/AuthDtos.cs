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

    public class RegisterDTO
    {
        [Required]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 100 characters.")]
        public string Name { get; set; }
        public string? JobTitle { get; set; }

        [Required]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [MinLength(6, ErrorMessage = "Password must contain atleast 6")]
        [StrongPassword]
        public string Password { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? Image { get; set; }

    }

    public class ForgetPasswordDto
    {
        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress]
        public string Email { get; set; }
    }


    public class ResetPasswordDto
    {
        public Guid UserId { get; set; }
        public string Token { get; set; }
        [StrongPassword]
        public string NewPassword { get; set; }
    }
    public class TokenRequestDto
    {
        public string RefreshToken { get; set; } = null!;
    }

    public class LogoutDto
    {
        public string AccessToken { get; set; }
    }

    public class GoogleSignInDto
    {
        public string IdToken { get; set; }
        public bool RememberMe { get; set; }
    }

}
