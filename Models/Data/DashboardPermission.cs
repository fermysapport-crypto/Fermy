using System.ComponentModel.DataAnnotations;

namespace Fermy_BackEnd.Models.Data
{
    public class DashBoardPermission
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

        public virtual List<DashBordRole> DashBordRoles { get; set; }
    }
}
