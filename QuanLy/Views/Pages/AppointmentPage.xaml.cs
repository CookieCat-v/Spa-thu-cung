using Microsoft.EntityFrameworkCore;
using QuanLy.Data;
using QuanLy.Models;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace QuanLy.Views.Pages
{
    public partial class AppointmentPage : Page
    {
        private readonly AppDbContext _context;
        private List<Appointment> _appointments = new();
        private ICollectionView? _appointmentView;

        public AppointmentPage(AppDbContext context)
        {
            InitializeComponent();
            _context = context;
            LoadAppointments();
        }

        private void LoadAppointments()
        {
            _appointments = _context.Appointments
                .AsNoTracking()
                .Include(appointment => appointment.Pet)
                .Include(appointment => appointment.Customer)
                .Include(appointment => appointment.Details)
                .ThenInclude(detail => detail.Service)
                .OrderByDescending(appointment => appointment.CreatedAt)
                .ToList();

            _appointmentView = CollectionViewSource.GetDefaultView(_appointments);
            _appointmentView.Filter = AppointmentMatchesFilters;
            AppointmentGrid.ItemsSource = _appointmentView;
        }

        private bool AppointmentMatchesFilters(object item)
        {
            if (item is not Appointment appointment)
                return false;

            string keyword = SearchTextBox.Text.Trim();
            bool matchesSearch = string.IsNullOrEmpty(keyword)
                || appointment.CustomerName.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                || appointment.Phone.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                || (appointment.PetNameSnapshot?.Contains(keyword, StringComparison.OrdinalIgnoreCase) ?? false);

            string status = (StatusFilter.SelectedItem as ComboBoxItem)
                ?.Content?.ToString() ?? "All Status";
            bool matchesStatus = status == "All Status" || appointment.Status == status;

            return matchesSearch && matchesStatus;
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e) =>
            _appointmentView?.Refresh();

        private void StatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e) =>
            _appointmentView?.Refresh();

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Clear();
            StatusFilter.SelectedIndex = 0;
            LoadAppointments();
        }

        private void AppointmentGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
        }

        private void Approve_Click(object sender, RoutedEventArgs e)
        {
            UpdateStatus(sender, "Confirmed", "Approved by clerk.");
        }

        private void Defer_Click(object sender, RoutedEventArgs e)
        {
            UpdateStatus(sender, "Deferred", "Deferred by clerk. Please contact the customer for a new time.");
        }

        private void Reject_Click(object sender, RoutedEventArgs e)
        {
            UpdateStatus(sender, "Cancelled", "Rejected by clerk.");
        }

        private void UpdateStatus(object sender, string status, string message)
        {
            if (GetAppointment(sender) is not { } appointment)
                return;

            try
            {
                var tracked = _context.Appointments.Find(appointment.AppointmentId);
                if (tracked is null)
                    return;

                tracked.Status = status;
                tracked.NeedsReview = false;
                tracked.ClerkMessage = message;
                _context.SaveChanges();
                LoadAppointments();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to update request: {ex.Message}", "Request Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private static Appointment? GetAppointment(object sender) =>
            (sender as FrameworkElement)?.DataContext as Appointment;
    }
}
