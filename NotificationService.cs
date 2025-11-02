using WaterTrackerBlazor.Models;
using System.Timers;

namespace WaterTrackerBlazor.Services
{
    public class NotificationService
    {
        private List<Notification> _notifications = new();
        private System.Timers.Timer _cleanupTimer;

        public event Action? OnNotificationsChanged;

        public NotificationService()
        {
            _cleanupTimer = new System.Timers.Timer(60000);
            _cleanupTimer.Elapsed += CleanupOldNotifications;
            _cleanupTimer.Start();
        }

        public List<Notification> GetNotifications() => _notifications;

        public void AddNotification(string title, string message, string type = "info", int duration = 5000)
        {
            var notification = new Notification
            {
                Title = title,
                Message = message,
                Type = type,
                Duration = duration
            };

            _notifications.Add(notification);
            OnNotificationsChanged?.Invoke();

            if (duration > 0)
            {
                _ = AutoRemoveNotification(notification, duration);
            }
        }

        private async Task AutoRemoveNotification(Notification notification, int duration)
        {
            await Task.Delay(duration);
            RemoveNotification(notification.Id);
        }

        public void RemoveNotification(string id)
        {
            _notifications.RemoveAll(n => n.Id == id);
            OnNotificationsChanged?.Invoke();
        }

        public void MarkAsRead(string id)
        {
            var notification = _notifications.FirstOrDefault(n => n.Id == id);
            if (notification != null)
            {
                notification.IsRead = true;
                OnNotificationsChanged?.Invoke();
            }
        }

        private void CleanupOldNotifications(object? sender, ElapsedEventArgs e)
        {
            var cutoffTime = DateTime.Now.AddHours(-24);
            _notifications.RemoveAll(n => n.CreatedAt < cutoffTime);
            OnNotificationsChanged?.Invoke();
        }

        public void AddSuccess(string message, string title = "Успех!")
        {
            AddNotification(title, message, "success");
        }

        public void AddWarning(string message, string title = "Внимание!")
        {
            AddNotification(title, message, "warning");
        }

        public void AddError(string message, string title = "Ошибка!")
        {
            AddNotification(title, message, "error");
        }

        public void AddInfo(string message, string title = "Информация")
        {
            AddNotification(title, message, "info");
        }

        public void AddGoalAchieved(int amount)
        {
            AddSuccess(
                "🎉 Цель достигнута!",
                $"Поздравляем! Вы достигли дневной нормы в {amount} мл воды!"
            );
        }
    }
}