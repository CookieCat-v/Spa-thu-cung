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
        private bool _initializingTime = true;
        public MainWindow(Customer customer, IServiceProvider services, ServiceSelectionView serviceView)
        {
            InitializeComponent();
            AppointmentDatePicker.DisplayDateStart = DateTime.Today;
            _customer = customer;
            _services = services;
            var vm = ActivatorUtilities.CreateInstance<CustomerDashboardViewModel>(
        services,
        customer.CustomerId
    );
            DataContext = vm;
            var timeParts = vm.SelectedBooking.StartTime.Split(':');
            StartHourTextBox.Text = timeParts[0];
            StartMinuteTextBox.Text = timeParts.Length > 1 ? timeParts[1] : "00";
            _initializingTime = false;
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

        private void TimeDigit_PreviewTextInput(object sender, TextCompositionEventArgs e) =>
            e.Handled = !e.Text.All(char.IsAsciiDigit);

        private void TimeField_GotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e) =>
            ((TextBox)sender).SelectAll();

        private void StartHourTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateBookingStartTime();
            if (!_initializingTime && StartHourTextBox.Text.Length == 2)
            {
                StartMinuteTextBox.Focus();
                StartMinuteTextBox.SelectAll();
            }
        }

        private void StartMinuteTextBox_TextChanged(object sender, TextChangedEventArgs e) =>
            UpdateBookingStartTime();

        private void UpdateBookingStartTime()
        {
            if (!_initializingTime && DataContext is CustomerDashboardViewModel vm)
                vm.SelectedBooking.StartTime = $"{StartHourTextBox.Text}:{StartMinuteTextBox.Text}";
        }

        private void MyAppointments_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is CustomerDashboardViewModel vm)
                vm.ShowAppointments(this);
        }
    }
    
}