using Microsoft.EntityFrameworkCore;
using QuanLy.Data;
using QuanLy.Models;
using System.Windows;

namespace QuanLy.Views
{
    public partial class CustomerAppointmentsWindow : Window
    {
        private readonly AppDbContext _context;
        private readonly int _customerId;

        public CustomerAppointmentsWindow(AppDbContext context, int customerId)
        {
            InitializeComponent();
            _context = context;
            _customerId = customerId;
            LoadRequests();
        }

        private void LoadRequests()
        {
            AppointmentsGrid.ItemsSource = _context.Appointments
                .AsNoTracking()
                .Include(appointment => appointment.Pet).ThenInclude(pet => pet.PetType)
                .Include(appointment => appointment.Details).ThenInclude(detail => detail.Service)
                .Where(appointment => appointment.CustomerId == _customerId)
                .OrderByDescending(appointment => appointment.CreatedAt)
                .ToList();
        }

        private void AppointmentsGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (AppointmentsGrid.SelectedItem is Appointment appointment)
            {
                new CustomerAppointmentDetailWindow(appointment) { Owner = this }.ShowDialog();
            }
        }

        private void ConfirmReschedule_Click(object sender, RoutedEventArgs e) =>
            RespondToReschedule(sender, accept: true);

        private void DeclineReschedule_Click(object sender, RoutedEventArgs e) =>
            RespondToReschedule(sender, accept: false);

        private void RespondToReschedule(object sender, bool accept)
        {
            if ((sender as FrameworkElement)?.DataContext is not Appointment appointment
                || !appointment.CanConfirmReschedule)
                return;
            if (accept && appointment.ProposedAppointmentDate <= DateTime.Now)
            {
                MessageBox.Show("The proposed start time has passed. Ask staff to choose another time.",
                    "Schedule Expired", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var prompt = accept
                ? $"Confirm the new appointment time {appointment.ProposedAppointmentDate:dd/MM/yyyy HH:mm}?"
                : "Declining the proposed time will cancel this appointment request. Continue?";
            if (MessageBox.Show(prompt, "Respond to Reschedule", MessageBoxButton.YesNo,
                    MessageBoxImage.Question) != MessageBoxResult.Yes)
                return;

            try
            {
                var tracked = _context.Appointments.FirstOrDefault(item =>
                    item.AppointmentId == appointment.AppointmentId && item.CustomerId == _customerId);
                if (tracked is null || tracked.Status != "Reschedule Pending" || tracked.ProposedAppointmentDate is null)
                    throw new InvalidOperationException("The proposed schedule is no longer available.");
                if (accept && tracked.ProposedAppointmentDate <= DateTime.Now)
                    throw new InvalidOperationException("The proposed start time has passed. Ask staff to choose another time.");

                if (accept)
                {
                    tracked.AppointmentDate = tracked.ProposedAppointmentDate.Value;
                    tracked.Status = tracked.PetId is null || tracked.NeedsReview ? "Needs Review" : "Confirmed";
                    tracked.NeedsReview = tracked.Status == "Needs Review";
                    tracked.ClerkMessage = tracked.NeedsReview
                        ? "Customer confirmed the proposed time. Staff must finish verifying the pet before approval."
                        : "Customer confirmed the proposed appointment time.";
                }
                else
                {
                    tracked.Status = "Cancelled";
                    tracked.ClerkMessage = "Customer declined the proposed appointment time; request cancelled.";
                }
                tracked.ProposedAppointmentDate = null;
                _context.SaveChanges();
                LoadRequests();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to update reschedule response: {ex.Message}", "Request Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelRequest_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as FrameworkElement)?.DataContext is not Appointment appointment)
                return;
            if (!appointment.CanBeCancelled)
                return;
            if (MessageBox.Show("Cancel this appointment request?", "Confirm Cancellation",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                return;

            try
            {
                var tracked = _context.Appointments.FirstOrDefault(item =>
                    item.AppointmentId == appointment.AppointmentId && item.CustomerId == _customerId);
                if (tracked is null)
                    throw new InvalidOperationException("The appointment request no longer exists.");
                tracked.Status = "Cancelled";
                tracked.ProposedAppointmentDate = null;
                tracked.ClerkMessage = string.IsNullOrWhiteSpace(tracked.ClerkMessage)
                    ? "Cancelled by customer."
                    : $"{tracked.ClerkMessage} Cancelled by customer.";
                _context.SaveChanges();
                LoadRequests();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to cancel request: {ex.Message}", "Cancellation Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
