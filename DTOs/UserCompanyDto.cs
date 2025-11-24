namespace Fermy_BackEnd.DTOs
{
    public class UserCompanyDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Logo { get; set; }
        public string Address { get; set; }

        public UserPlanDto Plan { get; set; }

        public List<UserBasicDto> Users { get; set; }
    }
}
