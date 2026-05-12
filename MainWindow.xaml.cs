using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using VendingFranchiser.Models;
using VendingFranchiser.Services;

namespace VendingFranchiser.Views
{
    public partial class MainWindow : Window
    {
        private readonly User _currentUser;

        public MainWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;

            TxtUserName.Text = user.Initials;
            TxtUserRole.Text = user.Role;
            TxtInitials.Text = GetInitials(user.FullName);

            var clockTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(30) };
            clockTimer.Tick += (s, e) => UpdateDateTime();
            clockTimer.Start();

            NotificationService.Instance.OnNotificationAdded += ShowToast;

            MainFrame.Navigate(new DashboardView());
        }

        private string GetInitials(string fullName)
        {
            if (string.IsNullOrEmpty(fullName)) return "?";
            var parts = fullName.Split(' ');
            if (parts.Length >= 2)
                return $"{parts[0][0]}{parts[1][0]}".ToUpper();
            return fullName[0].ToString().ToUpper();
        }

        private void UpdateDateTime() { }

        private void ShowToast(Notification notification)
        {
            var border = new Border
            {
                Background = notification.Type switch
                {
                    NotificationType.Critical => new SolidColorBrush(Color.FromRgb(244, 67, 54)),
                    NotificationType.Warning => new SolidColorBrush(Color.FromRgb(255, 152, 0)),
                    _ => new SolidColorBrush(Color.FromRgb(76, 175, 80))
                },
                CornerRadius = new CornerRadius(5),
                Padding = new Thickness(15, 10, 15, 10),
                Margin = new Thickness(10, 0, 10, 5)
            };

            var stack = new StackPanel();
            stack.Children.Add(new TextBlock
            {
                Text = $"{(notification.Type == NotificationType.Critical ? "❌" : notification.Type == NotificationType.Warning ? "⚠️" : "✓")} {notification.Message}",
                Foreground = Brushes.White,
                FontSize = 13,
                TextWrapping = TextWrapping.Wrap
            });

            border.Child = stack;
            NotificationsPanel.Items.Add(border);

            var closeTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(5) };
            closeTimer.Tick += (s, e) =>
            {
                NotificationsPanel.Items.Remove(border);
                closeTimer.Stop();
            };
            closeTimer.Start();
        }

        private void BtnProfile_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show($"Пользователь: {_currentUser.FullName}\nEmail: {_currentUser.Email}\nРоль: {_currentUser.Role}\n\nВыйти?",
                "Профиль", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnDashboard_Click(object sender, RoutedEventArgs e)
        {
            TxtPageTitle.Text = "Главная";
            MainFrame.Navigate(new DashboardView());
        }

        private void BtnMonitor_Click(object sender, RoutedEventArgs e)
        {
            TxtPageTitle.Text = "Монитор ТА";
            MainFrame.Navigate(new MonitorView());
        }

        private void BtnAdmin_Click(object sender, RoutedEventArgs e)
        {
            TxtPageTitle.Text = "Администрирование торговых автоматов";
            MainFrame.Navigate(new AdminView());
        }
    }
}