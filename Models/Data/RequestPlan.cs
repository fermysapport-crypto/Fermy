namespace Fermy_BackEnd.Models.Data
{
    public class RequestPlan
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid? UserId { get; set; }
        public User? User { get; set; }
        public Guid? companyId { get; set; }
        public Company? company { get; set; }

        public Guid PlanId { get; set; }
        public Plan Plan { get; set; }

        public string RequestType { get; set; }
        public string Status { get; set; } = "Pending";

        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }

}
