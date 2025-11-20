using Fermy_BackEnd.Models.Data;

public class Feature
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Endpoint { get; set; }      // رابط API المرتبط بالـ Feature
    public string Method { get; set; }        // GET, POST, PUT, DELETE
    public string? Description { get; set; }
    public Guid PermissionId { get; set; }
    public virtual Permission Permission { get; set; }
    public virtual List<PlanFeature> PlanFeatures { get; set; }
}