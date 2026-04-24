namespace HotelXAI.Web.Service
{
    public class NotificationService
    {
        public enum NotificationType
        {
            Success,
            Error,
            Warning,
            Info
        }

        public class Notification
        {
            public string Id { get; set; } = Guid.NewGuid().ToString();
            public string Message { get; set; } = string.Empty;
            public NotificationType Type { get; set; }
            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
            public int DurationMs { get; set; } = 5000;
        }

        private List<Notification> _notifications = new();
        public event Action? OnNotificationAdded;
        public event Action? OnNotificationRemoved;

        public IReadOnlyList<Notification> GetNotifications()
        {
            return _notifications.AsReadOnly();
        }

        public void Success(string message, int durationMs = 5000)
        {
            AddNotification(message, NotificationType.Success, durationMs);
        }

        public void Error(string message, int durationMs = 7000)
        {
            AddNotification(message, NotificationType.Error, durationMs);
        }

        public void Warning(string message, int durationMs = 6000)
        {
            AddNotification(message, NotificationType.Warning, durationMs);
        }

        public void Info(string message, int durationMs = 5000)
        {
            AddNotification(message, NotificationType.Info, durationMs);
        }

        private async void AddNotification(string message, NotificationType type, int durationMs)
        {
            var notification = new Notification
            {
                Message = message,
                Type = type,
                DurationMs = durationMs
            };

            _notifications.Add(notification);
            OnNotificationAdded?.Invoke();

            await Task.Delay(durationMs);
            RemoveNotification(notification.Id);
        }

        public void RemoveNotification(string id)
        {
            var notification = _notifications.FirstOrDefault(n => n.Id == id);
            if (notification != null)
            {
                _notifications.Remove(notification);
                OnNotificationRemoved?.Invoke();
            }
        }

        public void ClearAll()
        {
            _notifications.Clear();
            OnNotificationRemoved?.Invoke();
        }
    }
}
