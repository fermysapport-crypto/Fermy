namespace  Fermy_BackEnd.DTOs
{
    public class UserDto
    {
        public Guid Id { get; set; }
        public string IdentificationNumber { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public bool IsEmailConfirmed { get; set; }

        public RoleInputDto Role { get; set; }
        public ServiceProviderDto ServiceProvider { get; set; }
        public List<ConversationDto> Conversations { get; set; }

        public UserPlanDto Plan { get; set; }
        public UserCompanyDto Company { get; set; }
    }

    public class UserBasicDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }
}