using System.ComponentModel.DataAnnotations;

namespace Fermy_BackEnd.DTOs
{
    public class ForgetPasswordDto
    {
        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress]
        public string Email { get; set; }
    }
}
