using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Fermy_BackEnd.Models.Data;
using System.Security.Claims;
using System.Text.Json;

namespace Fermy_BackEnd.Middleware
{
    public class PermissionAuthorizationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IMemoryCache _cache;
        private readonly ILogger<PermissionAuthorizationMiddleware> _logger;

        public PermissionAuthorizationMiddleware(RequestDelegate next, IMemoryCache cache, ILogger<PermissionAuthorizationMiddleware> logger)
        {
            _next = next;
            _cache = cache;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, DbEntity dbContext)
        {
            try
            {
                var path = context.Request.Path.Value?.ToLower();
                if (string.IsNullOrEmpty(path) ||
                    path.Contains("/api/auth") ||
                    path.Contains("/swagger") ||
                    path.Contains("/health"))
                {
                    await _next(context);
                    return;
                }

                // ✅ Allow [AllowAnonymous]
                var endpointMetadata = context.GetEndpoint()?.Metadata;
                if (endpointMetadata?.GetMetadata<IAllowAnonymous>() != null)
                {
                    await _next(context);
                    return;
                }

                // ✅ Extract userId
                Guid userId = Guid.Empty;
                if (context.User.Identity?.IsAuthenticated == true)
                {
                    var claim = context.User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
                    if (claim != null) Guid.TryParse(claim.Value, out userId);
                }

                if (userId == Guid.Empty && context.Request.Headers.ContainsKey("X-UserId"))
                    Guid.TryParse(context.Request.Headers["X-UserId"], out userId);

                if (userId == Guid.Empty)
                {
                    await WriteError(context, StatusCodes.Status401Unauthorized,
                        "Unauthorized: Missing or invalid user identifier.");
                    return;
                }

                // ✅ Load permissions (cached)
                var cacheKey = $"user_permissions_{userId}";
                List<Permission>? permissions;

                if (!_cache.TryGetValue(cacheKey, out permissions))
                {
                    var user = await dbContext.Users
                        .Include(u => u.Role)
                            .ThenInclude(r => r.Permissions) 
                        .FirstOrDefaultAsync(u => u.Id == userId);

                    if (user == null)
                    {
                        await WriteError(context, StatusCodes.Status401Unauthorized, "User not found.");
                        return;
                    }

                    if (user.Role == null)
                    {
                        _logger.LogWarning("User {UserId} has no role assigned.", userId);
                        await WriteError(context, StatusCodes.Status403Forbidden, "User has no assigned role.");
                        return;
                    }

                    if (user.Role.Permissions == null || !user.Role.Permissions.Any())
                    {
                        _logger.LogWarning("User {UserId} with role {Role} has no permissions.", userId, user.Role.Name);
                        await WriteError(context, StatusCodes.Status403Forbidden, "User role has no permissions assigned.");
                        return;
                    }

                    permissions = user.Role.Permissions.ToList();
                    _cache.Set(cacheKey, permissions, TimeSpan.FromMinutes(5));
                }

                // Match endpoint and method
                var endpoint = context.Request.Path.Value!.ToLower().TrimEnd('/');
                var method = context.Request.Method.ToUpper();

                bool hasPermission = permissions.Any(p =>
                {
                    if (string.IsNullOrEmpty(p.Endpoint) || string.IsNullOrEmpty(p.Method))
                        return false;

                    var permEndpoint = p.Endpoint.ToLower().TrimEnd('/');
                    return (endpoint.StartsWith(permEndpoint) || permEndpoint.StartsWith(endpoint))
                           && p.Method.ToUpper() == method;
                });

                if (!hasPermission)
                {
                    _logger.LogWarning(
                        "Permission denied for user {UserId}. Endpoint: {Endpoint}, Method: {Method}. UserPermissions: {Perms}",
                        userId,
                        endpoint,
                        method,
                        string.Join(", ", permissions.Select(p => $"{p.Endpoint} [{p.Method}]"))
                    );

                    await WriteError(context, StatusCodes.Status403Forbidden,
                        $"Forbidden: You don't have permission to access {endpoint} [{method}].");
                    return;
                }

                // Pass to next
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in PermissionAuthorizationMiddleware: {Message}", ex.Message);
                await WriteError(context, StatusCodes.Status500InternalServerError,
                    $"Internal server error: {ex.Message}");
            }
        }

        private static async Task WriteError(HttpContext context, int status, string message)
        {
            if (!context.Response.HasStarted)
            {
                context.Response.StatusCode = status;
                context.Response.ContentType = "application/json";
                var errorResponse = new { success = false, status, message };
                await context.Response.WriteAsync(JsonSerializer.Serialize(errorResponse));
            }
        }
    }

    public static class PermissionAuthorizationMiddlewareExtensions
    {
        public static IApplicationBuilder UsePermissionAuthorization(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<PermissionAuthorizationMiddleware>();
        }
    }
}
