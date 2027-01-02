using Microsoft.Extensions.DependencyInjection;
using QuanLy.Data;
using QuanLy.Models;
using QuanLy.Services;
using QuanLy.ViewModels;
using QuanLy.Views.Pages;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using static MaterialDesignThemes.Wpf.Theme;

namespace QuanLy.Views
{
    /// <summary>
    /// Interaction logic for MainMenu.xaml
    /// </summary>
    public partial class MainMenu : Window
    {
        private readonly MainMenuViewModel _vm;
        private readonly IWindowService _windowService;
        private readonly IServiceProvider _services;
        private readonly User _currentUser;
        public MainMenu(User user, IServiceProvider services, MainMenuViewModel vm, IWindowService windowService)
        {
            InitializeComponent();
            _currentUser = user;
            _vm = vm;
            _vm.CurrentUser = user;
            _services = services;
            _windowService = windowService;
            AccountRoleText.Text = user.Role.ToString();
            bool canManage = user.Role.CanManageEmployees();
            AdminMenuButton.Visibility = canManage ? Visibility.Visible : Visibility.Collapsed;
            DataContext = _vm;
            _vm.NavigationRequested += NavigateToPage;
            MainFrame.Navigate(CreateDashboardPage());
        }
        private DashboardPage CreateDashboardPage() => new(
           _services.GetRequiredService<AppointmentService>(),
           _services.GetRequiredService<AppDbContext>(),
           _currentUser);
        private void NavigateToPage(string page)
        {
           
            switch (page)
            {
                case "Dashboard":
                    MainFrame.Navigate(CreateDashboardPage());
                    break;

                case "Appointments":
                    MainFrame.Navigate(new AppointmentPage(_services.GetRequiredService<AppDbContext>(), _currentUser));
                    break;

                case "Customers":
                    MainFrame.Navigate(_services.GetRequiredService<CustomerPage>());
                    break;
                case "Pets":
                    MainFrame.Navigate(new PetPage(_services.GetRequiredService<AppDbContext>(), _currentUser));
                    break;

                case "Employees":
                    if (_currentUser.Role.CanManageEmployees())
                        MainFrame.Navigate(_services.GetRequiredService<AdminEmployeesPage>());
                    break;

                case "Logout":
                    Logout();
                    break;


            }
        }
        private void AccountProfileArea_MouseLeftButtonUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            var context = _services.GetRequiredService<AppDbContext>();
            new AccountProfileWindow(context, _currentUser) { Owner = this }.ShowDialog();
        }

        private void Logout()
        {
            _windowService.ShowLoginWindow();
        }
        protected override void OnClosed(EventArgs e)
        {
            _vm.NavigationRequested -= NavigateToPage;

            base.OnClosed(e);
        }
    }
}
