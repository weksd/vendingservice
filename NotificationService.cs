using System;
using System.Collections.ObjectModel;
using System.Timers;

namespace VendingFranchiser.Services
{
    public class NotificationService
    {
        private static NotificationService _instance;
        public static NotificationService Instance => _instance ??= new NotificationService();

        public ObservableCollection<Notification> Notifications { get; } = new();
        public event Action<Notification> OnNotificationAdded;

        private NotificationService()
        {
            var timer = new System.Timers.Timer(5000);
            timer.Elapsed += (s, e) => GenerateRandomAlert();
            timer.Start();
        }

        public void ShowNotification(string message, NotificationType type, int machineId = 0)
        {
            var notification = new Notification
            {
                Message = message,
                Type = type,
                MachineId = machineId,
                CreatedAt = DateTime.Now
            };

            App.Current.Dispatcher.Invoke(() =>
            {
                Notifications.Insert(0, notification);
                OnNotificationAdded?.Invoke(notification);
                if (Notifications.Count > 5) Notifications.RemoveAt(5);
            });
        }

        public void RemoveNotification(Notification notification)
        {
            App.Current.Dispatcher.Invoke(() => Notifications.Remove(notification));
        }

        private void GenerateRandomAlert()
        {
            var random = new Random();
            if (random.Next(100) >= 30) return;

            var messages = new[]
            {
                "Внимание: низкий запас товаров",
                "Ошибка: нет сдачи в аппарате",
                "Успешно: товар выдан",
                "Требуется техническое обслуживание"
            };
            var types = new[] { NotificationType.Info, NotificationType.Warning, NotificationType.Critical };

            App.Current.Dispatcher.Invoke(() =>
                ShowNotification(messages[random.Next(messages.Length)],
                    types[random.Next(types.Length)],
                    random.Next(1, 5)));
        }
    }

    public class Notification
    {
        public string Message { get; set; }
        public NotificationType Type { get; set; }
        public int MachineId { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public enum NotificationType { Critical, Warning, Info }
}