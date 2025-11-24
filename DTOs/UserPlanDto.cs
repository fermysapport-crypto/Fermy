namespace Fermy_BackEnd.DTOs
{
    public class UserPlanDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public int Price { get; set; }
        public int DurationInDays { get; set; }
        public bool IsDefault { get; set; }

        public List<UserPlanFeatureDto> Features { get; set; }
    }
}