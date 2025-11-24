using System.ComponentModel.DataAnnotations;

namespace Fermy_BackEnd.DTOs
{
    public class RoleDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? Description { get; set; }
        public virtual List<PermissionDto>? Permissions { get; set; }
    }
}
