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

        private void CreatePet_Click(object sender, RoutedEventArgs e)
        {
            if (GetAppointment(sender) is not { } appointment)
                return;

            var customers = _context.Customers.AsNoTracking()
                .OrderBy(customer => customer.FullName).ToList();
            var petTypes = _context.PetTypes.AsNoTracking()
                .OrderBy(type => type.TypeName).ToList();

            Pet? initialPet = appointment.PetId.HasValue
                ? _context.Pets.Include(pet => pet.PetType)
                    .FirstOrDefault(pet => pet.PetId == appointment.PetId.Value)
                : null;

            if (initialPet is null)
            {
                initialPet = new Pet
                {
                    CustomerId = appointment.CustomerId,
                    PetName = appointment.PetNameSnapshot ?? string.Empty,
                    Breed = appointment.PetBreedSnapshot,
                    PetTypeId = petTypes.FirstOrDefault(type =>
                        type.TypeName == appointment.PetTypeSnapshot)?.PetTypeId ?? 0
                };
            }

            var dialog = new PetEditorWindow(customers, petTypes, initialPet)
            {
                Owner = Window.GetWindow(this)
            };
            if (dialog.ShowDialog() != true)
                return;

            try
            {
                Pet pet;
                if (appointment.PetId.HasValue)
                {
                    pet = _context.Pets.Find(appointment.PetId.Value)
                        ?? throw new InvalidOperationException("The pet no longer exists.");
                    pet.CustomerId = dialog.Pet.CustomerId;
                    pet.PetName = dialog.Pet.PetName;
                    pet.PetTypeId = dialog.Pet.PetTypeId;
                    pet.Breed = dialog.Pet.Breed;
                    pet.Gender = dialog.Pet.Gender;
                    pet.DateOfBirth = dialog.Pet.DateOfBirth;
                    pet.Weight = dialog.Pet.Weight;
                    pet.Notes = dialog.Pet.Notes;
                }
                else
                {
                    pet = dialog.Pet;
                    var existingPet = _context.Pets
                        .FirstOrDefault(candidate =>
                            candidate.CustomerId == pet.CustomerId &&
                            candidate.PetName.ToLower() == pet.PetName.ToLower());
                    if (existingPet is not null)
                    {
                        existingPet.PetTypeId = pet.PetTypeId;
                        existingPet.Breed = pet.Breed;
                        existingPet.Gender = pet.Gender;
                        existingPet.DateOfBirth = pet.DateOfBirth;
                        existingPet.Weight = pet.Weight;
                        existingPet.Notes = pet.Notes;
                        pet = existingPet;
                    }
                    else
                    {
                        pet.PetId = 0;
                        _context.Pets.Add(pet);
                    }
                }

                var tracked = _context.Appointments.Find(appointment.AppointmentId)
                    ?? throw new InvalidOperationException("The appointment no longer exists.");
                _context.SaveChanges();
                tracked.PetId = pet.PetId;
                tracked.NeedsReview = false;
                tracked.Status = "Pending";
                tracked.ClerkMessage = "Pet profile created and linked by clerk.";
                _context.SaveChanges();
                LoadAppointments();

                MessageBox.Show("Pet profile was created or linked and the request is ready for approval.",
                    "Pet Linked", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to create/link pet: {ex.Message}", "Pet Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Approve_Click(object sender, RoutedEventArgs e)
        {
            if (GetAppointment(sender) is not { } appointment)
                return;
            if (appointment.PetId is null || appointment.NeedsReview)
            {
                MessageBox.Show("Create or link the pet before approving this request.",
                    "Pet Required", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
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
