namespace Fermy_BackEnd.DTOs
{
    public class RequestPlanDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid CompanyId { get; set; }
        public Guid PlanId { get; set; }
        public string RequestType { get; set; }
        public string Status { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateRequestPlanDto
    {
        public Guid UserId { get; set; }
        public Guid CompanyId { get; set; }
        public Guid PlanId { get; set; }
        public string RequestType { get; set; }
        public string? Notes { get; set; }
    }


}
