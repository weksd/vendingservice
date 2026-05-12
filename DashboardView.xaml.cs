using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using VendingFranchiser.Services;

namespace VendingFranchiser.Views
{
    public partial class DashboardView : Page
    {
        private readonly DataService _dataService = new();

        public DashboardView()
        {
            InitializeComponent();
            LoadData();
            this.Loaded += (s, e) => DrawChart(true);
        }

        private void LoadData()
        {
            var machines = _dataService.GetAllMachines();
            if (machines.Count == 0) return;

            var working = machines.Count(m => m.MachineStatus == "Работает");
            var broken = machines.Count(m => m.MachineStatus == "Вышел из строя");
            var maint = machines.Count(m => m.MachineStatus == "В ремонте/на обслуживании");
            var total = machines.Count;

            var eff = total > 0 ? (int)((double)working / total * 100) : 0;
            TxtEfficiency.Text = $"{eff}%";
            TxtEfficiencyDesc.Text = $"{working} из {total} автоматов работают";
            TxtWorking.Text = $"{working} работают";
            TxtBroken.Text = $"{broken} не работает";
            TxtMaintenance.Text = $"{maint} на обслуживании";

            // Сводка
            var random = new Random();
            TxtMoneyInMachines.Text = $"{machines.Sum(m => m.CurrentMoney):N0} ₽";
            TxtChange.Text = $"{random.Next(5000, 20000):N0} ₽";
            TxtRevenueToday.Text = $"{random.Next(2000, 8000):N0} ₽";
            TxtRevenueYesterday.Text = $"{random.Next(2000, 8000):N0} ₽";
            TxtCollectedToday.Text = $"{random.Next(1000, 5000):N0} ₽";
            TxtCollectedYesterday.Text = $"{random.Next(0, 3000):N0} ₽";
            TxtServicedToday.Text = $"{random.Next(0, 5)}";
            TxtServicedYesterday.Text = $"{random.Next(0, 4)}";

            var news = new List<dynamic>
            {
                new { Title = "Обновление системы", Content = "Вышла новая версия ПО для всех аппаратов" },
                new { Title = "Новый франчайзи", Content = "К сети присоединился партнёр в Казани" },
                new { Title = "Плановое ТО", Content = "25.05.2026 — обслуживание сети" },
                new { Title = "Рекорд продаж", Content = "Вчера продажи выросли на 15%" }
            };
            NewsList.ItemsSource = news;
        }

        private void DrawChart(bool isAmount)
        {
            if (ChartCanvas == null) return;

            ChartCanvas.Children.Clear();
            var random = new Random();
            double[] data = new double[10];
            for (int i = 0; i < 10; i++)
                data[i] = isAmount ? random.Next(15000, 50000) : random.Next(20, 80);

            string[] days = { "Пн 01.05", "Вт 02.05", "Ср 03.05", "Чт 04.05", "Пт 05.05",
                              "Сб 06.05", "Вс 07.05", "Пн 08.05", "Вт 09.05", "Ср 10.05" };

            double max = data.Max();
            double width = ChartCanvas.ActualWidth > 10 ? ChartCanvas.ActualWidth : 650;
            double height = ChartCanvas.ActualHeight > 10 ? ChartCanvas.ActualHeight : 320;
            double barW = (width - 80) / 10 - 6;

            for (int i = 0; i < 10; i++)
            {
                double barH = (data[i] / max) * (height - 60);
                double x = 70 + i * (barW + 6);
                double y = height - 40 - barH;

                var rect = new Rectangle
                {
                    Width = barW > 0 ? barW : 30,
                    Height = barH > 0 ? barH : 5,
                    Fill = new SolidColorBrush(Color.FromRgb(26, 115, 232)),
                    RadiusX = 3,
                    RadiusY = 3
                };
                Canvas.SetLeft(rect, x);
                Canvas.SetTop(rect, y);
                ChartCanvas.Children.Add(rect);

                // Подпись дня
                var label = new TextBlock
                {
                    Text = days[i],
                    FontSize = 9,
                    Foreground = Brushes.Gray,
                    TextAlignment = TextAlignment.Center,
                    Width = 50
                };
                Canvas.SetLeft(label, x - 10);
                Canvas.SetTop(label, height - 20);
                ChartCanvas.Children.Add(label);

                // Значение над столбцом
                var valLabel = new TextBlock
                {
                    Text = isAmount ? $"₽{data[i] / 1000:N0}K" : $"{data[i]:N0}",
                    FontSize = 9,
                    Foreground = Brushes.DarkGray
                };
                Canvas.SetLeft(valLabel, x - 5);
                Canvas.SetTop(valLabel, y - 15);
                ChartCanvas.Children.Add(valLabel);
            }
        }

        private void RbChart_Changed(object sender, RoutedEventArgs e)
        {
            if (RbAmount != null)
                DrawChart(RbAmount.IsChecked == true);
        }
    }
}