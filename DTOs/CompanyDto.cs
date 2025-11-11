using Fermy_BackEnd.Models.Data;

namespace Fermy_BackEnd.DTOs
{
    public class CompanyDto
    {
        public string Name { get; set; }
        public string Logo { get; set; }
        public string Address { get; set; }

        public Guid PlanId { get; set; }
        public virtual Plan Plan { get; set; }

        public virtual List<User> Users { get; set; }
    }

}
