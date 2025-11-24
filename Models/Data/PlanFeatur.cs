
namespace Fermy_BackEnd.Models.Data
{
    public class PlanFeature
    {
        public Guid PlanId { get; set; }
        public virtual Plan Plan { get; set; }
        public int FeatureId { get; set; }
        public virtual Feature Feature { get; set; }
        public int? UsageLimit { get; set; }
        public int? UsageWindowInDays { get; set; }
        
    }
}
