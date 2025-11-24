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
        private readonly PermissionAuthorizationOptions _options;

        public PermissionAuthorizationMiddleware(
            RequestDelegate next,
            IMemoryCache cache,
            ILogger<PermissionAuthorizationMiddleware> logger,
            PermissionAuthorizationOptions options)
        {
            _next = next;
            _cache = cache;
            _logger = logger;
            _options = options;
        }

        public async Task InvokeAsync(HttpContext context, DbEntity db)
        {
            try
            {
                var path = context.Request.Path.Value?.ToLower();
                var method = context.Request.Method.ToUpper();

                if (string.IsNullOrEmpty(path) || _options.PublicPaths.Any(p => path.StartsWith(p)))
                {
                    await _next(context);
                    return;
                }

                var endpoint = context.GetEndpoint();
                if (endpoint?.Metadata.GetMetadata<IAllowAnonymous>() != null)
                {
                    await _next(context);
                    return;
                }

                var userId = ExtractUserId(context);

                if (userId == Guid.Empty)
                {
                    await Error(context, 401, "Unauthorized: Missing or invalid user identifier.");
                    return;
                }

                var cacheKey = $"perm_user_{userId}";
                var user = await LoadUserFromCache(cacheKey, userId, db);

                if (user == null)
                {
                    await Error(context, 401, "User not found.");
                    return;
                }

                // Admin bypass
                if (user.Role?.Name?.Equals("admin", StringComparison.OrdinalIgnoreCase) == true)
                {
                    await _next(context);
                    return;
                }

                if (user.Role?.Permissions == null || !user.Role.Permissions.Any())
                {
                    await Error(context, 403, "User has no permissions assigned.");
                    return;
                }

                // Determine the effective plan (personal or company)
                Plan effectivePlan = null!;
                DateTime? planStart = null, planEnd = null;

                if (user.Company != null && !user.IsOwner)
                {
                    // SubUser → use company plan
                    if (user.Company.Plan == null)
                    {
                        await Error(context, 403, "Company has no active plan.");
                        return;
                    }
                    effectivePlan = user.Company.Plan;
                    planStart = user.Company.PlanStartDate;
                    planEnd = user.Company.PlanEndDate;
                }
                else
                {
                    // Individual user or company owner → use personal plan
                    if (user.Plan == null)
                    {
                        await Error(context, 403, "User has no active plan.");
                        return;
                    }
                    effectivePlan = user.Plan;
                    planStart = user.PlanStartDate;
                    planEnd = user.PlanEndDate;
                }

                // Validate plan dates
                if (!planStart.HasValue)
                {
                    planStart = DateTime.UtcNow;
                    planEnd = DateTime.UtcNow.AddDays(effectivePlan.DurationInDays);

                    if (user.Company != null && !user.IsOwner)
                    {
                        user.Company.PlanStartDate = planStart;
                        user.Company.PlanEndDate = planEnd;
                    }
                    else
                    {
                        user.PlanStartDate = planStart;
                        user.PlanEndDate = planEnd;
                    }

                    await db.SaveChangesAsync();
                }

                if (planEnd.HasValue && DateTime.UtcNow > planEnd.Value)
                {
                    await Error(context, 403, "Your subscription plan has expired. Please renew.");
                    return;
                }

                // Match feature
                var matchedFeature = effectivePlan.PlanFeatures
                    .Select(pf => pf.Feature)
                    .FirstOrDefault(f =>
                        f.Permission.Endpoint.Equals(path, StringComparison.OrdinalIgnoreCase) &&
                        f.Permission.Method.Equals(method, StringComparison.OrdinalIgnoreCase));

                if (matchedFeature == null)
                {
                    await Error(context, 403, "Feature not found or not allowed for this endpoint.");
                    return;
                }

                // Check if Role has permission
                if (!user.Role.Permissions.Any(p => p.Id == matchedFeature.PermissionId))
                {
                    await Error(context, 403, "User role lacks permission for this feature.");
                    return;
                }

                // Validate usage
                if (_options.EnableUsageLogging)
                {
                    var planFeature = effectivePlan.PlanFeatures.First(pf => pf.FeatureId == matchedFeature.Id);

                    var now = DateTime.UtcNow;
                    var count = await db.UsageLogs.CountAsync(u =>
                        u.UserId == user.Id &&
                        u.FeatureId == matchedFeature.Id &&
                        u.Timestamp.Month == now.Month &&
                        u.Timestamp.Year == now.Year);

                    if (count >= planFeature.MaxUsagePerMonth)
                    {
                        await Error(context, 429, $"Feature usage exceeded ({planFeature.MaxUsagePerMonth}/month).");
                        return;
                    }

                    db.UsageLogs.Add(new UsageLog
                    {
                        UserId = user.Id,
                        FeatureId = matchedFeature.Id,
                        Timestamp = now
                    });

                    await db.SaveChangesAsync();
                }

                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Middleware Error");
                await Error(context, 500, "Internal server error occurred.");
            }
        }

        private Guid ExtractUserId(HttpContext context)
        {
            if (context.User.Identity?.IsAuthenticated == true)
            {
                var claim = context.User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
                if (claim != null && Guid.TryParse(claim.Value, out var id))
                    return id;
            }

            if (context.Request.Headers.TryGetValue("X-UserId", out var header) &&
                Guid.TryParse(header.ToString(), out var headerId))
                return headerId;

            return Guid.Empty;
        }

        private Task<User?> LoadUserFromCache(string cacheKey, Guid userId, DbEntity db)
        {
            return Task.FromResult(_cache.GetOrCreate(cacheKey, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = _options.CacheDuration;

                return db.Users
                    .Include(u => u.Role)
                        .ThenInclude(r => r.Permissions)
                    .Include(u => u.Plan)
                        .ThenInclude(p => p.PlanFeatures)
                            .ThenInclude(pf => pf.Feature)
                                .ThenInclude(f => f.Permission)
                    .Include(u => u.Company)
                        .ThenInclude(c => c.Plan)
                            .ThenInclude(p => p.PlanFeatures)
                                .ThenInclude(pf => pf.Feature)
                                    .ThenInclude(f => f.Permission)
                    .FirstOrDefault(u => u.Id == userId);
            }));
        }

        private static async Task Error(HttpContext context, int status, string message)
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
}
