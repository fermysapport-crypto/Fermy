using Fermy_BackEnd.Models.Data;

public class Feature
{
    public int Id { get; set; }

    public string Name { get; set; }

    public string? Description { get; set; }
    public Guid PermissionId { get; set; }
    public Permission Permission { get; set; }
    public virtual List<PlanFeature> PlanFeatures { get; set; }
}
