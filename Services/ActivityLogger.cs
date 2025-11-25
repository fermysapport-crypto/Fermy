using Fermy_BackEnd.Models.Data;

namespace Fermy_BackEnd.Services
{
    public class ActivityLogger
    {
        private readonly DbEntity _db;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ActivityLogger(DbEntity db, IHttpContextAccessor httpContextAccessor)
        {
            _db = db;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task LogAsync(ActivityEventType eventType, Guid? userId = null, Guid? relatedEntityId = null, object? detailsObj = null)
        {
            var ctx = _httpContextAccessor.HttpContext;
            var ip = ctx?.Connection?.RemoteIpAddress?.ToString();
            var ua = ctx?.Request?.Headers["User-Agent"].FirstOrDefault();

            string? details = null;
            if (detailsObj != null)
                details = System.Text.Json.JsonSerializer.Serialize(detailsObj);

            var log = new ActivityLog
            {
                UserId = userId,
                EventType = eventType,
                RelatedEntityId = relatedEntityId,
                Details = details,
                IpAddress = ip,
                UserAgent = ua,
                CreatedAt = DateTime.UtcNow
            };

            _db.ActivityLogs.Add(log);
            await _db.SaveChangesAsync();
        }
    }

}
