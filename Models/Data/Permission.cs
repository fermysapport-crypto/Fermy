using Fermy_BackEnd.Models.Data;
using System.ComponentModel.DataAnnotations;

public class Permission
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public string Name { get; set; }

    [Required]
    public string Endpoint { get; set; }

    [Required]
    public string Method { get; set; }

    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int? FeatureId { get; set; }
    public Feature Feature { get; set; }
    public virtual List<Role> Roles { get; set; }
}
