using Fermy_BackEnd.Models.Data;

namespace Fermy_BackEnd.Services
{
    public class NotificationService
    {
        private readonly DbEntity _db;

        public NotificationService(DbEntity db)
        {
            _db = db;
        }

        public async Task PushAsync(Guid? userId, string title, string msg)
        {
            var n = new Notification
            {
                UserId = userId,
                Title = title,
                Message = msg
            };

            _db.Notifications.Add(n);
            await _db.SaveChangesAsync();
        }
    }

}
