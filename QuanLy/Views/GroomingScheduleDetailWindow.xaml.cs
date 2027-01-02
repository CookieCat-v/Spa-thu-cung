using Microsoft.EntityFrameworkCore;
using QuanLy.Data;
using QuanLy.Models;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace QuanLy.Views
{
    public partial class GroomingScheduleDetailWindow : Window
    {
        private readonly AppDbContext _context;
        private readonly Appointment _appointment;
        private readonly User _user;
        private readonly Employee? _currentGroomer;

        public GroomingScheduleDetailWindow(AppDbContext context, Appointment appointment, User user)
        {
            InitializeComponent();
            _context = context;
            _appointment = appointment;
            _user = user;
            CustomerTextBox.Text = appointment.CustomerName;
            PetTextBox.Text = appointment.PetNameSnapshot ?? appointment.Pet?.PetName ?? "Not specified";
            AppointmentDatePicker.SelectedDate = appointment.AppointmentDate.Date;
            StartTimeTextBox.Text = appointment.AppointmentDate.ToString("HH:mm", CultureInfo.InvariantCulture);
            NotesTextBox.Text = appointment.Notes;
            StatusComboBox.SelectedItem = StatusComboBox.Items
                .OfType<ComboBoxItem>().FirstOrDefault(item => item.Content?.ToString() == appointment.Status);

            var groomers = context.Employees.AsNoTracking()
                .Where(employee => employee.IsActive
                    && (employee.Position == "Groomer" || employee.Position == "Grooming"))
                .OrderBy(employee => employee.FullName).ToList();
            GroomerComboBox.ItemsSource = groomers;
            _currentGroomer = groomers.FirstOrDefault(employee => employee.UserId == user.UserId);

            var assignedId = appointment.Details.Select(detail => detail.EmployeeId).FirstOrDefault(id => id.HasValue);
            GroomerComboBox.SelectedValue = assignedId;
            GroomerComboBox.IsEnabled = user.Role.CanManageEmployees();

            var services = context.Services.AsNoTracking().Where(service => service.IsActive)
                .OrderBy(service => service.ServiceName).ToList();
            ServicesListBox.ItemsSource = services;
            foreach (var detail in appointment.Details)
            {
                var service = services.FirstOrDefault(item => item.ServiceId == detail.ServiceId);
                if (service is not null)
                    ServicesListBox.SelectedItems.Add(service);
            }

            if (_currentGroomer is not null && !user.Role.CanManageEmployees())
                GroomerComboBox.SelectedValue = _currentGroomer.EmployeeId;
        }

        private void TimeDigit_PreviewTextInput(object sender, TextCompositionEventArgs e) =>
            e.Handled = !e.Text.All(char.IsAsciiDigit);

        private void TimeField_GotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e) =>
            ((TextBox)sender).SelectAll();

        private void Complete_Click(object sender, RoutedEventArgs e)
        {
            StatusComboBox.SelectedIndex = 2;
            Save_Click(sender, e);
        }

        private void Defer_Click(object sender, RoutedEventArgs e)
        {
            StatusComboBox.SelectedIndex = 1;
            Save_Click(sender, e);
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            StatusComboBox.SelectedIndex = 3;
            Save_Click(sender, e);
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (AppointmentDatePicker.SelectedDate is not DateTime date
                || !TimeSpan.TryParseExact(StartTimeTextBox.Text.Trim(), new[] { @"h\:mm", @"hh\:mm" }, CultureInfo.InvariantCulture, out var time)
                || time < TimeSpan.Zero || time >= TimeSpan.FromDays(1))
            {
                MessageBox.Show("Enter a valid appointment date and start time.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (ServicesListBox.SelectedItems.Count == 0)
            {
                MessageBox.Show("Select at least one service.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var status = (StatusComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Confirmed";
            if (status is not ("Completed" or "Cancelled") && date.Date.Add(time) <= DateTime.Now)
            {
                MessageBox.Show("The start time must be later than the current time.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (GroomerComboBox.SelectedValue is not int groomerId)
            {
                MessageBox.Show("Select a groomer.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using var transaction = _context.Database.BeginTransaction();
            try
            {
                var tracked = _context.Appointments.Include(item => item.Details)
                    .FirstOrDefault(item => item.AppointmentId == _appointment.AppointmentId)
                    ?? throw new InvalidOperationException("The appointment no longer exists.");

                if (_currentGroomer is not null && !tracked.Details.Any(detail => detail.EmployeeId == _currentGroomer.EmployeeId)
                    && !tracked.Status.Equals("Completed", StringComparison.Ordinal))
                {
                    throw new UnauthorizedAccessException("This grooming schedule is not assigned to your account.");
                }

                tracked.AppointmentDate = date.Date.Add(time);
                tracked.Status = status;
                tracked.ProposedAppointmentDate = null;
                tracked.NeedsReview = false;
                tracked.Notes = string.IsNullOrWhiteSpace(NotesTextBox.Text) ? null : NotesTextBox.Text.Trim();
                tracked.ClerkMessage = status == "Completed"
                    ? "The grooming appointment was completed."
                    : status == "Deferred"
                        ? "The grooming schedule was deferred."
                        : status == "Cancelled"
                            ? "The grooming schedule was cancelled."
                            : tracked.ClerkMessage;

                _context.AppointmentDetails.RemoveRange(tracked.Details);
                tracked.Details.Clear();
                foreach (Service service in ServicesListBox.SelectedItems)
                {
                    tracked.Details.Add(new AppointmentDetail
                    {
                        AppointmentId = tracked.AppointmentId,
                        ServiceId = service.ServiceId,
                        EmployeeId = groomerId,
                        Quantity = 1,
                        UnitPrice = service.Price
                    });
                }
                _context.SaveChanges();
                transaction.Commit();
                DialogResult = true;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                MessageBox.Show($"Unable to update grooming schedule: {ex.Message}", "Schedule Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
