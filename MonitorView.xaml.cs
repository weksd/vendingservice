using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using VendingFranchiser.Models;
using VendingFranchiser.Services;

namespace VendingFranchiser.Views
{
    public partial class MonitorView : Page
    {
        private readonly DataService _dataService = new();
        private List<VendingMachine> _allMachines = new();

        public MonitorView()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            _allMachines = _dataService.GetAllMachines();
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            var filtered = _allMachines.AsQueryable();

            switch (CmbStatus.SelectedIndex)
            {
                case 1: filtered = filtered.Where(m => m.MachineStatus == "Работает"); break;
                case 2: filtered = filtered.Where(m => m.MachineStatus == "Вышел из строя"); break;
                case 3: filtered = filtered.Where(m => m.MachineStatus == "В ремонте/на обслуживании"); break;
            }

            switch (CmbPayment.SelectedIndex)
            {
                case 1: filtered = filtered.Where(m => m.PaymentType == "с оплатой картой"); break;
                case 2: filtered = filtered.Where(m => m.PaymentType == "с оплатой наличными"); break;
                case 3: filtered = filtered.Where(m => m.PaymentType == "два вида оплаты"); break;
            }

            var result = filtered.ToList();

            if (result.Count == 0)
            {
                DgMachines.Visibility = Visibility.Collapsed;
                TxtNoResults.Visibility = Visibility.Visible;
            }
            else
            {
                DgMachines.Visibility = Visibility.Visible;
                TxtNoResults.Visibility = Visibility.Collapsed;
                DgMachines.ItemsSource = result;
            }

            var working = result.Count(m => m.MachineStatus == "Работает");
            var broken = result.Count(m => m.MachineStatus == "Вышел из строя");
            var maint = result.Count(m => m.MachineStatus == "В ремонте/на обслуживании");
            var totalMoney = result.Sum(m => m.CurrentMoney);

            TxtTotal.Text = $"Итого автоматов: {result.Count} ({working} / {broken} / {maint})";
            TxtMoney.Text = $"Денег в автоматах: {totalMoney:N0} ₽";
        }

        private void DgMachines_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            var machine = e.Row.DataContext as VendingMachine;
            if (machine != null)
            {
                if (machine.MachineStatus == "Вышел из строя")
                    e.Row.Background = new SolidColorBrush(Color.FromRgb(255, 235, 238));
                else if (machine.MachineStatus == "В ремонте/на обслуживании")
                    e.Row.Background = new SolidColorBrush(Color.FromRgb(227, 242, 253));
            }
        }

        private void TxtStatusColor_Loaded(object sender, RoutedEventArgs e)
        {
            var textBlock = sender as TextBlock;
            var machine = textBlock.DataContext as VendingMachine;
            if (machine != null)
            {
                textBlock.Foreground = machine.MachineStatus switch
                {
                    "Работает" => new SolidColorBrush(Color.FromRgb(76, 175, 80)),
                    "Вышел из строя" => new SolidColorBrush(Color.FromRgb(244, 67, 54)),
                    "В ремонте/на обслуживании" => new SolidColorBrush(Color.FromRgb(33, 150, 243)),
                    _ => new SolidColorBrush(Color.FromRgb(158, 158, 158))
                };
            }
        }

        private void BtnApply_Click(object sender, RoutedEventArgs e) => ApplyFilters();
        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            CmbStatus.SelectedIndex = 0;
            CmbPayment.SelectedIndex = 0;
            ApplyFilters();
        }
    }
}