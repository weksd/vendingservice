using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using VendingFranchiser.Models;
using VendingFranchiser.Services;

namespace VendingFranchiser.Views
{
    public partial class AdminView : Page
    {
        private readonly DataService _dataService = new();
        private List<VendingMachine> _allMachines = new();
        private int _currentPage = 1;
        private int _pageSize = 10;
        private string _searchText = "";

        public AdminView()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            _allMachines = _dataService.GetAllMachines();
            ApplyPagination();
        }

        private void ApplyPagination()
        {
            if (DgAdmin == null) return;

            var filtered = _allMachines.AsQueryable();

            if (!string.IsNullOrWhiteSpace(_searchText))
                filtered = filtered.Where(m =>
                    m.Model.ToLower().Contains(_searchText) ||
                    m.Location.ToLower().Contains(_searchText));

            var total = filtered.Count();
            var totalPages = total == 0 ? 1 : (total + _pageSize - 1) / _pageSize;

            if (_currentPage > totalPages) _currentPage = totalPages;
            if (_currentPage < 1) _currentPage = 1;

            var paged = filtered
                .Skip((_currentPage - 1) * _pageSize)
                .Take(_pageSize)
                .ToList();

            DgAdmin.ItemsSource = paged;

            var from = total == 0 ? 0 : (_currentPage - 1) * _pageSize + 1;
            var to = System.Math.Min(_currentPage * _pageSize, total);
            TxtRecords.Text = $"Показано {from}-{to} из {total}";
            TxtPage.Text = $"{_currentPage}/{totalPages}";
        }

        private void CmbPageSize_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (CmbPageSize.SelectedItem is ComboBoxItem item)
            {
                _pageSize = int.Parse(item.Content.ToString());
                _currentPage = 1;
                ApplyPagination();
            }
        }

        private void TxtSearch_Changed(object sender, TextChangedEventArgs e)
        {
            _searchText = TxtSearch.Text.ToLower();
            _currentPage = 1;
            ApplyPagination();
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            _searchText = TxtSearch.Text.ToLower();
            _currentPage = 1;
            ApplyPagination();
        }

        private void BtnPrev_Click(object sender, RoutedEventArgs e)
        {
            if (_currentPage > 1) { _currentPage--; ApplyPagination(); }
        }

        private void BtnNext_Click(object sender, RoutedEventArgs e)
        {
            var total = _allMachines.Count;
            var totalPages = total == 0 ? 1 : (total + _pageSize - 1) / _pageSize;
            if (_currentPage < totalPages) { _currentPage++; ApplyPagination(); }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Форма добавления ТА будет здесь", "Добавление");
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var id = (int)((Button)sender).Tag;
            MessageBox.Show($"Редактирование ТА #{id}", "Редактирование");
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var id = (int)((Button)sender).Tag;
            var result = MessageBox.Show($"Удалить аппарат #{id}?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                _dataService.DeleteMachine(id);
                LoadData();
                NotificationService.Instance.ShowNotification($"Аппарат #{id} удалён", NotificationType.Warning);
            }
        }

        private void BtnDetachModem_Click(object sender, RoutedEventArgs e)
        {
            var id = (int)((Button)sender).Tag;
            var result = MessageBox.Show($"Отвязать модем от ТА #{id}? Значение станет '-1'",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                _dataService.DetachModem(id);
                LoadData();
                NotificationService.Instance.ShowNotification($"Модем ТА #{id} отвязан", NotificationType.Warning);
            }
        }
    }
}