using Microsoft.Extensions.DependencyInjection;
using QuanLy.Models;
using QuanLy.ViewModels;
using QuanLy.Views.Controls;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace QuanLy
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly Customer _customer;
        private readonly IServiceProvider _services;
        public MainWindow(Customer customer, IServiceProvider services, ServiceSelectionView serviceView)
        {
            InitializeComponent();
            _customer = customer;
            _services = services;
            var vm = ActivatorUtilities.CreateInstance<CustomerDashboardViewModel>(
        services,
        customer.CustomerId
    );
            DataContext = vm;
            ServiceSelectionContainer.Content = serviceView;
        }

        private void Click_Home(object sender, RoutedEventArgs e)
        {
            main_scroll.ScrollToHome();
        }

        private void Click_Services(object sender, RoutedEventArgs e)
        {
            main_scroll.ScrollToVerticalOffset(225);
        }

        private void Click_Appointment(object sender, RoutedEventArgs e)
        {
            main_scroll.ScrollToBottom();
        }

        private void MyAppointments_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is CustomerDashboardViewModel vm)
                vm.ShowAppointments(this);
        }
    }
    
}