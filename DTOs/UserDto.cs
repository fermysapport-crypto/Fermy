using  Fermy_BackEnd.Models.Data;
using System.ComponentModel.DataAnnotations;

namespace  Fermy_BackEnd.DTOs
{
    public class UserDto
    {
        public Guid Id { get; set; }
        public string IdentificationNumber { get; set; }
        public string Name { get; set; }
        public string? Image { get; set; }
        public string Email { get; set; }
        public bool IsEmailConfirmed { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? JobTitle { get; set; }

        public Plan? Plan { get; set; }
        public RoleWithPermissionsDto Role { get; set; }
        public ServiceProviderDto? ServiceProvider { get; set; }

        public List<ConversationDto>? Conversations { get; set; }
    }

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

        public Role Role { get; set; }

        public List<Guid>? PermissionIds { get; set; }

        public ServiceProviderDto? ServiceProvider { get; set; }
    }

}