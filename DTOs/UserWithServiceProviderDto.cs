namespace Fermy_BackEnd.DTOs
{
    public class UserWithServiceProviderDto
    {
        public Guid UserId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }

        // Service provider fields
        public string License { get; set; }
        public string? BarNumber { get; set; }
        public string? Services { get; set; }
        public string? Specializations { get; set; }
        public int ExperienceYears { get; set; }
        public bool IsActivated { get; set; }
    }
}

