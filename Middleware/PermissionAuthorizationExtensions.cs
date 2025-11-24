namespace Fermy_BackEnd.Middleware
{
    public static class PermissionAuthorizationExtensions
    {
        public static IServiceCollection AddPermissionAuthorization(
            this IServiceCollection services,
            Action<PermissionAuthorizationOptions>? configure = null)
        {
            var options = new PermissionAuthorizationOptions();
            configure?.Invoke(options);

            services.AddSingleton(options);
            return services;
        }

        public static IApplicationBuilder UsePermissionAuthorizationMiddleware(
            this IApplicationBuilder app)
        {
            return app.UseMiddleware<PermissionAuthorizationMiddleware>();
        }
    }
}
