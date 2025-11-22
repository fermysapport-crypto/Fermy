using System.ComponentModel.DataAnnotations;

namespace Fermy_BackEnd.Models.Data
{
    public class PlanDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        public string? Description { get; set; }
        public int Price { get; set; }
        public int DurationInDays { get; set; }
        public bool IsDefault { get; set; }

        public virtual List<PlanFeature> PlanFeatures { get; set; } = new();
        public List<Company>? Companies { get; set; }
        public List<User>? Users { get; set; }
    }
}
