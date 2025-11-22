using System.ComponentModel.DataAnnotations;

namespace Fermy_BackEnd.Models.Data
{
    public class UsageLog
    {
        public int Id { get; set; }

        [Required]
        public Guid UserId { get; set; }
        public virtual User user { get; set; }

        [Required]
        public int FeatureId { get; set; }
        public virtual Feature feature { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
