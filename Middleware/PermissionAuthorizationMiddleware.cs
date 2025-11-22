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

        public PermissionAuthorizationMiddleware(
            RequestDelegate next,
            IMemoryCache cache,
            ILogger<PermissionAuthorizationMiddleware> logger)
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
                var method = context.Request.Method.ToUpper();

                // Public endpoints
                if (string.IsNullOrEmpty(path) ||
                    path.Contains("/api/auth") ||
                    path.Contains("/swagger") ||
                    path.Contains("/health") ||
                    path.Contains("/api/home"))
                {
                    await _next(context);
                    return;
                }

                // Anonymous allowed
                var endpointMetadata = context.GetEndpoint()?.Metadata;
                if (endpointMetadata?.GetMetadata<IAllowAnonymous>() != null)
                {
                    await _next(context);
                    return;
                }

                // Extract userId
                Guid userId = Guid.Empty;

                if (context.User.Identity?.IsAuthenticated == true)
                {
                    var claim = context.User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
                    if (claim != null)
                        Guid.TryParse(claim.Value, out userId);
                }

                if (userId == Guid.Empty && context.Request.Headers.ContainsKey("X-UserId"))
                    Guid.TryParse(context.Request.Headers["X-UserId"], out userId);

                if (userId == Guid.Empty)
                {
                    await WriteError(context, StatusCodes.Status401Unauthorized, "Unauthorized: Missing or invalid user identifier.");
                    return;
                }

                // Load user with cache
                var cacheKey = $"user_permissions_{userId}";
                var user = _cache.GetOrCreate(cacheKey, entry =>
                {
                    entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);

                    return dbContext.Users
                        .Include(u => u.Role)
                            .ThenInclude(r => r.Permissions)
                        .Include(u => u.Plan)
                            .ThenInclude(p => p.PlanFeatures)
                                .ThenInclude(pf => pf.Feature)
                                    .ThenInclude(f => f.Permission)
                        .FirstOrDefault(u => u.Id == userId);
                });

                if (user == null)
                {
                    await WriteError(context, StatusCodes.Status401Unauthorized, "User not found.");
                    return;
                }

                // Admin bypass
                if (user.Role?.Name?.ToLower() == "admin")
                {
                    await _next(context);
                    return;
                }

                if (user.Role?.Permissions == null || !user.Role.Permissions.Any())
                {
                    await WriteError(context, StatusCodes.Status403Forbidden, "User has no permissions assigned.");
                    return;
                }

                // Check plan
                if (user.Plan == null)
                {
                    await WriteError(context, StatusCodes.Status403Forbidden, "User has no active plan.");
                    return;
                }

                if (user.Plan.PlanFeatures == null || !user.Plan.PlanFeatures.Any())
                {
                    await WriteError(context, StatusCodes.Status403Forbidden, "Plan has no features assigned.");
                    return;
                }

                // Match feature by Permission.Endpoint / Permission.Method
                var feature = user.Plan.PlanFeatures
                    .Select(pf => pf.Feature)
                    .FirstOrDefault(f => f.Permission.Endpoint.ToLower() == path &&
                                         f.Permission.Method.ToUpper() == method);

                if (feature == null)
                {
                    await WriteError(context, StatusCodes.Status403Forbidden,
                        "Feature not found or not allowed for this endpoint.");
                    return;
                }

                // Check if Role has matching Permission
                if (!user.Role.Permissions.Any(p => p.Id == feature.PermissionId))
                {
                    await WriteError(context, StatusCodes.Status403Forbidden,
                        "User role lacks permission for this feature.");
                    return;
                }

                // PlanFeature usage
                var planFeature = user.Plan.PlanFeatures
                    .FirstOrDefault(pf => pf.FeatureId == feature.Id);

                if (planFeature == null)
                {
                    await WriteError(context, StatusCodes.Status403Forbidden, "Feature not included in user's plan.");
                    return;
                }

                // Fair usage
                var currentMonth = DateTime.UtcNow.Month;
                var currentYear = DateTime.UtcNow.Year;

                var usageCount = await dbContext.UsageLogs.CountAsync(u =>
                    u.UserId == userId &&
                    u.FeatureId == feature.Id &&
                    u.Timestamp.Month == currentMonth &&
                    u.Timestamp.Year == currentYear);

                if (usageCount >= planFeature.MaxUsagePerMonth)
                {
                    await WriteError(context, StatusCodes.Status429TooManyRequests,
                        $"Feature usage limit exceeded ({planFeature.MaxUsagePerMonth}/month).");
                    return;
                }

                // Log usage
                dbContext.UsageLogs.Add(new UsageLog
                {
                    UserId = userId,
                    FeatureId = feature.Id,
                    Timestamp = DateTime.UtcNow
                });

                await dbContext.SaveChangesAsync();

                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in PermissionAuthorizationMiddleware");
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
                await context.Response.WriteAsync(JsonSerializer.Serialize(new
                {
                    success = false,
                    status,
                    message
                }));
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
