using System.ComponentModel.DataAnnotations;

namespace Fermy_BackEnd.Models.Data
{
    public class DashbordUsers
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string IdentificationNumber { get; set; }
        public string? JobTitle { get; set; }
        [Required]
        [StringLength(50, MinimumLength = 3)]
        public string Name { get; set; }
        public string? Image { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public string PasswordHash { get; set; }
        public bool IsEmailConfirmed { get; set; } = false;
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public Guid DashBordRole_id { get; set; }
        public virtual DashBordRole DashBordRole { get; set; }
    }
}
