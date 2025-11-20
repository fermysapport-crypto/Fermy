using System.ComponentModel.DataAnnotations;

namespace Fermy_BackEnd.Models.Data
{
    public class Permission
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required(ErrorMessage = "Display name is required")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Permission key is required")]
        public string Endpoint { get; set; }
        public string Method { get; set; }

        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual List<Role>? Roles { get; set; }
        public virtual List<Feature>? Features { get; set; }
    }
}
