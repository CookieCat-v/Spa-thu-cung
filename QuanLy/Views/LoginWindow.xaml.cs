using Microsoft.Extensions.DependencyInjection;
using QuanLy.Data;
using QuanLy.Models;
using QuanLy.ViewModels;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace QuanLy.Views
{
    public partial class LoginWindow : Window
    {
        private readonly IServiceProvider _services;
        public LoginWindow(LoginViewModel vm, IServiceProvider services)
        {
            InitializeComponent();
            _services = services;
            DataContext = vm;

            vm.LoginSuccess += OnLoginSuccess;
        }

        private void OnLoginSuccess(User user)
        {
            Window mainWindow;
            if (user.Role == UserRole.Customer)
            {
                mainWindow = ActivatorUtilities.CreateInstance<MainWindow>(_services, user);
            }
            else
            {
                mainWindow = ActivatorUtilities.CreateInstance<MainMenu>(_services, user);
            }
            Application.Current.MainWindow = mainWindow;
            mainWindow.Show();
            Close();
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (this.DataContext != null)
            {
                ((dynamic)this.DataContext).Password = ((PasswordBox)sender).Password;
            }
        }

        private void NameTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
        }

        // Sự kiện mở cửa sổ đăng ký và điền sẵn CCCD vào ô đăng nhập sau khi tạo xong
        private void BtnOpenRegister_Click(object sender, RoutedEventArgs e)
        {
            var dbContext = new AppDbContext();
            var registerVm = new CustomerRegisterViewModel(dbContext);
            var registerView = new CustomerRegisterView(registerVm);

            var registerWindow = new Window
            {
                Title = "Customer Registration",
                Content = registerView,
                Width = 850,
                Height = 650,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                Background = Brushes.LightSeaGreen
            };

            registerVm.RegisterSuccess += createdUser =>
            {
                registerWindow.Close();
                NameTextBox.Text = createdUser.Username;
                PasswordBox.Focus();
            };

            registerWindow.ShowDialog();
        }
    }
}