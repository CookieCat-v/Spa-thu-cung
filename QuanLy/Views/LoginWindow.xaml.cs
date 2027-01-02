
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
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

        private void LoginWindow_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter || Keyboard.Modifiers != ModifierKeys.None)
                return;

            Control[] inputs;
            System.Windows.Input.ICommand? submitCommand;
            switch (AuthTabs.SelectedIndex)
            {
                case 0:
                    inputs = new Control[] { EmployeeUsernameTextBox, PasswordBox };
                    submitCommand = (DataContext as LoginViewModel)?.LoginCommand;
                    break;
                case 1:
                    inputs = new Control[] { CustomerUsernameTextBox, CustomerPasswordBox };
                    submitCommand = (DataContext as LoginViewModel)?.CustomerLoginCommand;
                    break;
                case 2:
                    inputs = new Control[]
                    {
                        RegisterFullNameTextBox, RegisterPhoneTextBox, RegisterEmailTextBox,
                        RegisterUsernameTextBox, RegisterPasswordBox, ConfirmPasswordBox
                    };
                    submitCommand = (DataContext as LoginViewModel)?.RegisterCommand;
                    break;
                default:
                    return;
            }

            int currentIndex = Array.FindIndex(inputs, input => input.IsKeyboardFocusWithin);
            if (currentIndex < 0)
                return;

            e.Handled = true;
            if (currentIndex < inputs.Length - 1)
            {
                inputs[currentIndex + 1].Focus();
                return;
            }

            if (submitCommand?.CanExecute(null) == true)
                submitCommand.Execute(null);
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
