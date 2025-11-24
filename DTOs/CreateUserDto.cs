using System.ComponentModel.DataAnnotations;

namespace Fermy_BackEnd.DTOs
{
    public class CreateUserDto
    {
        [Required(ErrorMessage = "Password is required")]
        [StrongPassword]
        public string PasswordHash { get; set; }
        public string? JobTitle { get; set; }
        [Required(ErrorMessage = "Name is required")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 50 characters")]
        public string Name { get; set; }
        public string Image { get; set; }
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        public string Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public Guid RoleId { get; set; }
        public ServiceProviderDto? ServiceProvider { get; set; }
    }
}
