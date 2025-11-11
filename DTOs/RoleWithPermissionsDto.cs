namespace  Fermy_BackEnd.DTOs
{

    public class RoleInputDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        
    }

    public class PermissionDto
    {
        public Guid? Id { get; set; }
        public string Name { get; set; }
        public string Endpoint { get; set; }
        public string Method { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    public class RoleWithPermissionsDto
    {
        public Guid? Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<PermissionDto> Permissions { get; set; } = new();
    }
}