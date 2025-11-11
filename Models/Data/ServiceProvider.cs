using System.ComponentModel.DataAnnotations;

namespace Fermy_BackEnd.Models.Data
{
    public class ServiceProvider
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required(ErrorMessage = "License number is required")]
        public string License { get; set; }

        [Required(ErrorMessage = "Bar number is required")]
        public string BarNumber { get; set; }

        [Required(ErrorMessage = "Services is required")]
        public string Services { get; set; }

        [Required(ErrorMessage = "Specializations is required")]
        public string Specializations { get; set; }

        [Required(ErrorMessage = "ExperienceYears is required")]
        public int ExperienceYears { get; set; }
        public bool IsActivated { get; set; } = false;

        [Required]
        public Guid UserId { get; set; }
        public virtual User User { get; set; }
    }
}
