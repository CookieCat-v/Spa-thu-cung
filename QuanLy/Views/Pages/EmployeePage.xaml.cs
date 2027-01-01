using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Extensions.DependencyInjection;
using QuanLy.Models;
using QuanLy.Services;

namespace QuanLy.Views.Pages
{
    public partial class EmployeePage : Page
    {
        private readonly IServiceProvider _services;
        private readonly User _currentUser;
        private ObservableCollection<EmployeeListItem> _employees = new();
        private ICollectionView? _employeeView;

        public EmployeePage(User currentUser, IServiceProvider services)
        {
            InitializeComponent();
            _currentUser = currentUser;
            _services = services;
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            using var scope = _services.CreateScope();
            var employeeService = scope.ServiceProvider.GetRequiredService<EmployeeService>();

            _employees = new ObservableCollection<EmployeeListItem>(employeeService.GetEmployees());
            _employeeView = CollectionViewSource.GetDefaultView(_employees);
            EmployeeGrid.ItemsSource = _employeeView;
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            if (_employeeView == null) return;

            string keyword = SearchTextBox.Text.Trim();
            string position = (PositionFilter.SelectedItem as ComboBoxItem)
                ?.Content?.ToString() ?? "Tất cả vị trí";

            bool Has(string? text) =>
                text?.Contains(keyword, StringComparison.OrdinalIgnoreCase) == true;

            _employeeView.Filter = obj =>
                obj is EmployeeListItem emp
                && (keyword == string.Empty || Has(emp.FullName) || Has(emp.Phone))
                && (position == "Tất cả vị trí" || string.Equals(emp.Position, position, StringComparison.OrdinalIgnoreCase));
        }

        private void OpenEmployeeDialog(EmployeeListItem? employee)
        {
            var dialog = new EmployeeDialogWindow(_services, _currentUser, employee)
            {
                Owner = Application.Current.MainWindow
            };

            if (dialog.ShowDialog() == true)
            {
                LoadEmployees();
            }
        }

        private void AddEmployee_Click(object sender, RoutedEventArgs e)
        {
            OpenEmployeeDialog(null);
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilter();
        }

        private void PositionFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_employeeView != null)
                ApplyFilter();
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Clear();
            PositionFilter.SelectedIndex = 0;
            LoadEmployees();
        }

        private void EmployeeGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var source = e.OriginalSource as DependencyObject;
            while (source != null && source is not DataGridRow)
                source = VisualTreeHelper.GetParent(source);

            if (source is DataGridRow row && row.Item is EmployeeListItem employee)
            {
                OpenEmployeeDialog(employee);
            }
        }
    }
}
