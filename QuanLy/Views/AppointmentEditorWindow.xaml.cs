using Microsoft.EntityFrameworkCore;
using QuanLy.Data;
using QuanLy.Models;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace QuanLy.Views
{
    public partial class AppointmentEditorWindow : Window
    {
        private readonly AppDbContext _context;
        private readonly Appointment? _appointment;
        private readonly List<Service> _services;
        private readonly List<Pet> _pets;
        private readonly bool _canManageGrooming;
        private bool _initializingTime = true;

        public AppointmentEditorWindow(AppDbContext context, Appointment? appointment = null, bool canManageGrooming = false)
        {
            InitializeComponent();
            _context = context;
            _appointment = appointment;
            _canManageGrooming = canManageGrooming;
            TitleText.Text = appointment is null ? "Add Appointment" : "Appointment Details";
            _services = context.Services.AsNoTracking().Where(service => service.IsActive)
                .OrderBy(service => service.ServiceName).ToList();
            _pets = context.Pets.AsNoTracking().OrderBy(pet => pet.PetName).ToList();
            CustomerComboBox.ItemsSource = context.Customers.AsNoTracking()
                .OrderBy(customer => customer.FullName).ToList();
            PetComboBox.ItemsSource = _pets;
            ServicesListBox.ItemsSource = _services;
            StatusComboBox.SelectedValue = appointment?.Status ?? "Pending";
            if (!canManageGrooming)
            {
                var completedItem = StatusComboBox.Items
                    .OfType<ComboBoxItem>()
                    .FirstOrDefault(item => item.Content?.ToString() == "Completed");
                if (completedItem is not null)
                    StatusComboBox.Items.Remove(completedItem);
            }
            var initialTime = appointment?.ProposedAppointmentDate ?? appointment?.AppointmentDate ?? DateTime.Now.AddHours(1);
            AppointmentDatePicker.SelectedDate = initialTime.Date;
            StartHourTextBox.Text = initialTime.ToString("HH", CultureInfo.InvariantCulture);
            StartMinuteTextBox.Text = initialTime.ToString("mm", CultureInfo.InvariantCulture);
            _initializingTime = false;
            GroomerAssignmentPanel.Visibility = canManageGrooming ? Visibility.Visible : Visibility.Collapsed;
            GroomerComboBox.ItemsSource = context.Employees.AsNoTracking()
                .Where(employee => employee.IsActive
                    && (employee.Position == "Groomer" || employee.Position == "Grooming"))
                .OrderBy(employee => employee.FullName).ToList();
            GroomerComboBox.SelectedValue = appointment?.Details
                .Select(detail => detail.EmployeeId).FirstOrDefault(employeeId => employeeId.HasValue);
            ProposedScheduleText.Text = appointment?.ProposedAppointmentDate is DateTime proposed
                ? $"Waiting for customer confirmation: {proposed:dd/MM/yyyy HH:mm}"
                : string.Empty;
            NotesTextBox.Text = appointment?.Notes ?? string.Empty;
            ClerkMessageTextBox.Text = appointment?.ClerkMessage ?? string.Empty;
            CreatePetButton.Visibility = appointment is null ? Visibility.Collapsed : Visibility.Visible;
            DeleteButton.Visibility = appointment is null ? Visibility.Collapsed : Visibility.Visible;
            DeleteButton.IsEnabled = appointment?.Status is "Completed" or "Cancelled";
            ReviewActionsPanel.Visibility = appointment is null ? Visibility.Collapsed : Visibility.Visible;

            if (appointment is not null)
            {
                CustomerComboBox.SelectedValue = appointment.CustomerId;
                PetComboBox.SelectedValue = appointment.PetId;
                foreach (var detail in appointment.Details)
                {
                    var service = _services.FirstOrDefault(item => item.ServiceId == detail.ServiceId);
                    if (service is not null)
                        ServicesListBox.SelectedItems.Add(service);
                }
            }

            CustomerComboBox.SelectionChanged += CustomerComboBox_SelectionChanged;
            StatusComboBox.SelectionChanged += StatusComboBox_SelectionChanged;
            CustomerComboBox_SelectionChanged(this, null!);
            StatusComboBox_SelectionChanged(this, null!);
        }

        private void TimeDigit_PreviewTextInput(object sender, System.Windows.Input.TextCompositionEventArgs e) =>
            e.Handled = !e.Text.All(char.IsAsciiDigit);

        private void TimeField_GotKeyboardFocus(object sender, System.Windows.Input.KeyboardFocusChangedEventArgs e) =>
            ((TextBox)sender).SelectAll();

        private void StartHourTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!_initializingTime && StartHourTextBox.Text.Length == 2)
            {
                StartMinuteTextBox.Focus();
                StartMinuteTextBox.SelectAll();
            }
        }

        private void StatusComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (GroomerComboBox is not null)
                GroomerComboBox.IsEnabled = _canManageGrooming
                    && (StatusComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() == "Confirmed";
        }

        private bool TryGetSelectedSchedule(out DateTime schedule)
        {
            schedule = default;
            if (AppointmentDatePicker.SelectedDate is not DateTime date
                || StartHourTextBox.Text.Length != 2
                || StartMinuteTextBox.Text.Length != 2
                || !int.TryParse(StartHourTextBox.Text, NumberStyles.None, CultureInfo.InvariantCulture, out int hour)
                || !int.TryParse(StartMinuteTextBox.Text, NumberStyles.None, CultureInfo.InvariantCulture, out int minute)
                || hour > 23 || minute > 59)
                return false;

            schedule = date.Date.AddHours(hour).AddMinutes(minute);
            return true;
        }

        private void CustomerComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CustomerComboBox.SelectedValue is not int customerId)
                return;
            var ownedPets = _pets.Where(pet => pet.CustomerId == customerId).ToList();
            PetComboBox.ItemsSource = ownedPets;
            if (PetComboBox.SelectedItem is Pet selected && selected.CustomerId != customerId)
                PetComboBox.SelectedItem = null;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (CustomerComboBox.SelectedItem is not Customer customer)
            {
                MessageBox.Show("Select a customer.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            Pet? pet = PetComboBox.SelectedItem as Pet;
            if (ServicesListBox.SelectedItems.Count == 0)
            {
                MessageBox.Show("Select at least one service.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var status = (StatusComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString()
                ?? _appointment?.Status ?? "Pending";
            if (_appointment?.Status == "Reschedule Pending" && status is not ("Reschedule Pending" or "Cancelled"))
            {
                MessageBox.Show("The customer must confirm or decline the proposed time before staff can change its status.",
                    "Customer Response Required", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (status == "Confirmed" && pet is null)
            {
                MessageBox.Show("Create or link the pet before approving this appointment.", "Pet Required", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!TryGetSelectedSchedule(out var schedule))
            {
                MessageBox.Show("Enter a valid time using two digits for the hour and minutes.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (status is not ("Completed" or "Cancelled") && schedule <= DateTime.Now)
            {
                MessageBox.Show("The appointment start time must be later than the current time.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using var transaction = _context.Database.BeginTransaction();
            try
            {
                var tracked = _appointment is null
                    ? new Appointment { CustomerId = customer.CustomerId, CustomerName = customer.FullName, Phone = customer.Phone, Email = customer.Email }
                    : _context.Appointments.Include(item => item.Details)
                        .FirstOrDefault(item => item.AppointmentId == _appointment.AppointmentId)
                        ?? throw new InvalidOperationException("The appointment no longer exists.");
                int? currentGroomerId = tracked.Details.Select(detail => detail.EmployeeId)
                    .FirstOrDefault(employeeId => employeeId.HasValue);

                tracked.CustomerId = customer.CustomerId;
                tracked.CustomerName = customer.FullName;
                tracked.Phone = customer.Phone;
                tracked.Email = customer.Email;
                tracked.PetId = pet?.PetId;
                if (pet is not null)
                {
                    tracked.PetNameSnapshot = pet.PetName;
                    tracked.PetTypeSnapshot = _context.PetTypes.Where(type => type.PetTypeId == pet.PetTypeId)
                        .Select(type => type.TypeName).FirstOrDefault();
                    tracked.PetBreedSnapshot = pet.Breed;
                }
                if (status == "Reschedule Pending")
                    tracked.ProposedAppointmentDate = schedule;
                else
                {
                    if (_appointment is null || status != "Cancelled")
                        tracked.AppointmentDate = schedule;
                    tracked.ProposedAppointmentDate = null;
                }
                tracked.Status = pet is null && status == "Pending" ? "Needs Review" : status;
                tracked.Notes = string.IsNullOrWhiteSpace(NotesTextBox.Text) ? null : NotesTextBox.Text.Trim();
                tracked.NeedsReview = pet is null && tracked.Status is ("Pending" or "Needs Review");
                tracked.ClerkMessage = string.IsNullOrWhiteSpace(ClerkMessageTextBox.Text) ? null : ClerkMessageTextBox.Text.Trim();

                if (_appointment is null)
                    _context.Appointments.Add(tracked);
                else
                {
                    _context.AppointmentDetails.RemoveRange(tracked.Details);
                    tracked.Details.Clear();
                }

                int? assignedGroomerId = _canManageGrooming && status == "Confirmed"
                    ? GroomerComboBox.SelectedValue as int?
                    : currentGroomerId;
                foreach (Service service in ServicesListBox.SelectedItems)
                {
                    tracked.Details.Add(new AppointmentDetail
                    {
                        ServiceId = service.ServiceId,
                        EmployeeId = assignedGroomerId,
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
                MessageBox.Show($"Unable to save appointment: {ex.Message}", "Save Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Approve_Click(object sender, RoutedEventArgs e)
        {
            if (_appointment is null)
                return;
            if (PetComboBox.SelectedItem is not Pet)
            {
                MessageBox.Show("Create or link the pet before approving this request.", "Pet Required",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            StatusComboBox.SelectedValue = "Confirmed";
            ClerkMessageTextBox.Text = "Your appointment request has been approved.";
            Save_Click(sender, e);
        }

        private void Reject_Click(object sender, RoutedEventArgs e)
        {
            StatusComboBox.SelectedValue = "Cancelled";
            ClerkMessageTextBox.Text = "Your appointment request has been rejected by staff.";
            Save_Click(sender, e);
        }

        private void Reschedule_Click(object sender, RoutedEventArgs e)
        {
            if (!TryGetSelectedSchedule(out var schedule) || schedule <= DateTime.Now
                || (_appointment is not null && schedule == _appointment.AppointmentDate))
            {
                MessageBox.Show("Choose a different start time later than now.", "Reschedule",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            StatusComboBox.SelectedValue = "Reschedule Pending";
            ClerkMessageTextBox.Text = "Staff proposed a new appointment time. Confirm or decline the proposed schedule in My Requests.";
            Save_Click(sender, e);
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (_appointment is null)
                return;
            var existing = _context.Appointments.AsNoTracking()
                .FirstOrDefault(item => item.AppointmentId == _appointment.AppointmentId);
            if (existing is null)
            {
                MessageBox.Show("The appointment no longer exists.", "Delete Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (existing.Status is not ("Completed" or "Cancelled"))
            {
                MessageBox.Show("An appointment can only be deleted after it is completed or rejected.", "Delete Not Allowed",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (MessageBox.Show("Delete this appointment and its service details?", "Confirm Delete",
                    MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;
            try
            {
                var tracked = _context.Appointments.Include(item => item.Details)
                    .FirstOrDefault(item => item.AppointmentId == _appointment.AppointmentId);
                if (tracked is null)
                    throw new InvalidOperationException("The appointment no longer exists.");
                if (tracked.Status is not ("Completed" or "Cancelled"))
                    throw new InvalidOperationException("Only completed or rejected appointments can be deleted.");
                _context.AppointmentDetails.RemoveRange(tracked.Details);
                _context.Appointments.Remove(tracked);
                _context.SaveChanges();
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to delete appointment: {ex.Message}", "Delete Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CreatePet_Click(object sender, RoutedEventArgs e)
        {
            if (_appointment is null)
                return;
            if (CustomerComboBox.SelectedItem is not Customer customer)
            {
                MessageBox.Show("Select the pet owner first.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var types = _context.PetTypes.AsNoTracking().OrderBy(type => type.TypeName).ToList();
            if (types.Count == 0)
            {
                MessageBox.Show("No pet types are available.", "Pet Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            var draft = PetComboBox.SelectedItem as Pet ?? new Pet
            {
                CustomerId = customer.CustomerId,
                PetName = _appointment.PetNameSnapshot ?? string.Empty,
                PetTypeId = types.FirstOrDefault(type => type.TypeName == _appointment.PetTypeSnapshot)?.PetTypeId ?? types[0].PetTypeId,
                Breed = _appointment.PetBreedSnapshot
            };
            var dialog = new PetEditorWindow(CustomerComboBox.ItemsSource.Cast<Customer>(), types, draft) { Owner = this };
            if (dialog.ShowDialog() != true)
                return;
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                Pet pet;
                if (dialog.Pet.PetId > 0)
                {
                    pet = _context.Pets.Find(dialog.Pet.PetId)
                        ?? throw new InvalidOperationException("The selected pet no longer exists.");
                    CopyPet(dialog.Pet, pet);
                }
                else
                {
                    pet = dialog.Pet;
                    pet.PetId = 0;
                    _context.Pets.Add(pet);
                }
                _context.SaveChanges();
                var appointment = _context.Appointments.Find(_appointment.AppointmentId)
                    ?? throw new InvalidOperationException("The appointment no longer exists.");
                appointment.PetId = pet.PetId;
                appointment.NeedsReview = false;
                appointment.Status = "Pending";
                appointment.ClerkMessage = "Pet profile created or linked. Request is ready for review.";
                _context.SaveChanges();
                transaction.Commit();
                _pets.Add(pet);
                CustomerComboBox_SelectionChanged(this, null!);
                PetComboBox.SelectedValue = pet.PetId;
                ClerkMessageTextBox.Text = appointment.ClerkMessage;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                MessageBox.Show($"Unable to create or link pet: {ex.Message}", "Pet Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private static void CopyPet(Pet source, Pet destination)
        {
            destination.CustomerId = source.CustomerId;
            destination.PetTypeId = source.PetTypeId;
            destination.PetName = source.PetName;
            destination.Breed = source.Breed;
            destination.Gender = source.Gender;
            destination.DateOfBirth = source.DateOfBirth;
            destination.Weight = source.Weight;
            destination.Notes = source.Notes;
            destination.ImagePath = source.ImagePath;
            destination.IsInShop = source.IsInShop;
        }
    }
}
