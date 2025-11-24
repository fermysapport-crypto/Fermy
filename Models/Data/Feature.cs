using Fermy_BackEnd.Models.Data;

public class Feature
{
    public int Id { get; set; }

    public string Name { get; set; }

    public string? Description { get; set; }
    public virtual List<Permission> Permissions { get; set; } = new();

    public virtual List<PlanFeature> PlanFeatures { get; set; } = new();
}
