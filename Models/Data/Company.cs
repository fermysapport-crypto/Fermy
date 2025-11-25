namespace Fermy_BackEnd.Models.Data
{
    public class Company
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; }
        public string Logo { get; set; }
        public string Address { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Guid PlanId { get; set; }
        public virtual Plan Plan { get; set; }
        public DateTime? PlanStartDate { get; set; }
        public DateTime? PlanEndDate { get; set; }
        public virtual List<User> Users { get; set; }
        public virtual List<RequestPlan> RequestPlans { get; set; } = new();

    }

}
