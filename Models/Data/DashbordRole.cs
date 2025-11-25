using System.ComponentModel.DataAnnotations;

namespace Fermy_BackEnd.Models.Data
{
    public class DashBordRole
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required(ErrorMessage = "Role name is required")]
        public string Name { get; set; }

        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual List<DashbordUsers>? DashbordUsers { get; set; }
        public virtual List<DashBoardPermission>? DashBoardPermissions { get; set; }

        public static implicit operator DashBordRole(List<Role> v)
        {
            throw new NotImplementedException();
        }
    }
}
