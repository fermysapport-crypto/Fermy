namespace Fermy_BackEnd.DTOs
{
    public class UserServiceProviderDto
    {
        public Guid Id { get; set; }
        public string? License { get; set; }
        public string? BarNumber { get; set; }
        public string? Services { get; set; }
        public string? Specializations { get; set; }
        public int? ExperienceYears { get; set; }
        public bool? IsActivated { get; set; } = false;
    }
}
