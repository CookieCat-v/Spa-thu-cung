
using System.Windows;
using System.Windows.Controls;
using Microsoft.Extensions.DependencyInjection;

using QuanLy.Models;
using QuanLy.ViewModels;

namespace QuanLy.Views
{
    public partial class LoginWindow : Window
    {
        private readonly IServiceProvider _services;

        public LoginWindow(
            LoginViewModel vm,
            IServiceProvider services)
        {
            InitializeComponent();

            _services = services;
            DataContext = vm;

            vm.EmployeeLoginSuccess += OpenEmployeeDashboard;
            vm.CustomerLoginSuccess += OpenCustomerDashboard;

            vm.RegisterSuccess += () =>
            {
                RegisterPasswordBox.Clear();
                ConfirmPasswordBox.Clear();
            };
        }

        private void PasswordBox_PasswordChanged(
            object sender, RoutedEventArgs e)
        {
            if (DataContext is LoginViewModel vm)
                vm.Password = ((PasswordBox)sender).Password;
        }

        private void CustomerPasswordBox_PasswordChanged(
            object sender, RoutedEventArgs e)
        {
            if (DataContext is LoginViewModel vm)
                vm.CustomerPassword =
                    ((PasswordBox)sender).Password;
        }

        private void RegisterPasswordBox_PasswordChanged(
            object sender, RoutedEventArgs e)
        {
            if (DataContext is LoginViewModel vm)
                vm.RegisterPassword =
                    ((PasswordBox)sender).Password;
        }

        private void ConfirmPasswordBox_PasswordChanged(
            object sender, RoutedEventArgs e)
        {
            if (DataContext is LoginViewModel vm)
                vm.ConfirmPassword =
                    ((PasswordBox)sender).Password;
        }

        private void OpenEmployeeDashboard(User user)
        {
            // Thay MainMenu bằng cửa sổ Employee Dashboard
            // hiện tại trong project của bạn.
            var dashboard =
                ActivatorUtilities.CreateInstance<MainMenu>(
                    _services, user);

            Application.Current.MainWindow = dashboard;

            dashboard.Show();
            Close();
        }

        private void OpenCustomerDashboard(Customer customer)
        {
            var currentCustomer =
    _services.GetRequiredService<CurrentCustomer>();

            currentCustomer.CustomerId = customer.CustomerId;
            var dashboard =
                ActivatorUtilities.CreateInstance<MainWindow>(
                    _services, customer);

            Application.Current.MainWindow = dashboard;

            dashboard.Show();
            Close();
        }
    }
}
