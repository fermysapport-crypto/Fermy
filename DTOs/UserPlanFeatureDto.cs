namespace Fermy_BackEnd.DTOs
{
    public class UserPlanFeatureDto
    {
        public int FeatureId { get; set; }
        public string FeatureName { get; set; }
        public string? FeatureDescription { get; set; }
        public Guid PermissionId { get; set; }
        public string PermissionName { get; set; }
        public int MaxUsagePerMonth { get; set; }
    }
}
