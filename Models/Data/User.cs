using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Fermy_BackEnd.Models.Data
{
    public class User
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
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Guid? PlanId { get; set; }
        public virtual Plan? Plan { get; set; }
        public DateTime? PlanStartDate { get; set; }
        public DateTime? PlanEndDate { get; set; }
        public Guid? CompanyId { get; set; }
        public virtual Company? Company { get; set; }
        public bool IsOwner { get; set; } = false;

        [ForeignKey(nameof(Role))]
        public Guid Role_Id { get; set; }
        public virtual Role Role { get; set; }

        public virtual ServiceProvider? ServiceProvider { get; set; }
        public virtual List<Conversation>? Conversations { get; set; }
        public virtual List<RequestPlan> RequestPlans { get; set; } = new();
        public virtual ICollection<Notification> Notifications { get; set; }

    }
}