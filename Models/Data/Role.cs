using System.ComponentModel.DataAnnotations;

namespace Fermy_BackEnd.Models.Data
{
    public class Role
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required(ErrorMessage = "Role name is required")]
        public string Name { get; set; }

        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual List<User>? Users { get; set; }
        public virtual List<Permission>? Permissions { get; set; }

        public static implicit operator Role(List<Role> v)
        {
            throw new NotImplementedException();
        }
    }
}
