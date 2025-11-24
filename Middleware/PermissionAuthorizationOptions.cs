namespace Fermy_BackEnd.Middleware
{
    public class PermissionAuthorizationOptions
    {
        public TimeSpan CacheDuration { get; set; } = TimeSpan.FromMinutes(5);

        public List<string> PublicPaths { get; set; } = new()
        {
            "/api/auth",
            "/swagger",
            "/health",
            "/api/home"
        };

        public bool EnableUsageLogging { get; set; } = true;
    }
}
