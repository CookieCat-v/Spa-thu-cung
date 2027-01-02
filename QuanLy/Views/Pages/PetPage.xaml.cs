using Microsoft.EntityFrameworkCore;
using QuanLy.Data;
using QuanLy.Models;
using QuanLy.Services;
using QuanLy.Views;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace QuanLy.Views.Pages
{
    public partial class PetPage : Page
    {
        private readonly AppDbContext _context;
        private readonly User _user;
        private List<Pet> _pets = new();
        private ICollectionView? _petView;

        public PetPage(AppDbContext context, User user)
        {
            InitializeComponent();
            _context = context;
            _user = user;
            Loaded += PetPage_Loaded;
            Unloaded += PetPage_Unloaded;
        }

        private void PetPage_Loaded(object sender, RoutedEventArgs e)
        {
            PetShopStatusNotifier.StatusChanged -= PetShopStatusChanged;
            PetShopStatusNotifier.StatusChanged += PetShopStatusChanged;
            LoadPets();
        }

        private void PetPage_Unloaded(object sender, RoutedEventArgs e) =>
            PetShopStatusNotifier.StatusChanged -= PetShopStatusChanged;

        private void PetShopStatusChanged(int petId) => LoadPets();

        private void LoadPets()
        {
            try
            {
                var now = DateTime.Now;
                var latestAtShopAppointments = _context.Appointments.AsNoTracking()
                    .Where(appointment => appointment.Status == "Confirmed"
                        && appointment.PetId.HasValue
                        && appointment.AppointmentDate <= now)
                    .GroupBy(appointment => appointment.PetId!.Value)
                    .Select(group => new
                    {
                        PetId = group.Key,
                        LatestAppointmentDate = group.Max(appointment => appointment.AppointmentDate)
                    })
                    .ToDictionary(item => item.PetId, item => item.LatestAppointmentDate);

                _pets = _context.Pets
                    .AsNoTracking()
                    .Include(pet => pet.Customer)
                    .Include(pet => pet.PetType)
                    .OrderBy(pet => pet.PetName)
                    .ToList();

                foreach (var pet in _pets)
                {
                    if (latestAtShopAppointments.TryGetValue(pet.PetId, out var appointmentDate)
                        && (pet.ShopStatusOverrideAt is null || appointmentDate > pet.ShopStatusOverrideAt))
                    {
                        pet.IsInShop = true;
                    }
                    else if (pet.ShopStatusOverrideAt is null)
                    {
                        pet.IsInShop = false;
                    }
                }

                _petView = CollectionViewSource.GetDefaultView(_pets);
                _petView.Filter = PetMatchesFilters;
                PetsItemsControl.ItemsSource = _petView;
                TotalPetsText.Text = _pets.Count.ToString();
                UpdateEmptyMessage();
            }
            catch (Exception ex)
            {
                EmptyMessage.Text = "Unable to load pets from the database.";
                EmptyMessage.Visibility = Visibility.Visible;
                MessageBox.Show(
                    $"Unable to load pets: {ex.Message}",
                    "Pet List Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private bool PetMatchesFilters(object item)
        {
            if (item is not Pet pet)
                return false;

            bool isInShopSection = PetSectionsTabControl.SelectedIndex == 0;
            if (isInShopSection && !pet.IsInShop)
                return false;

            string keyword = SearchTextBox.Text.Trim();
            bool matchesSearch = string.IsNullOrEmpty(keyword)
                || pet.PetName.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                || (pet.Breed?.Contains(keyword, StringComparison.OrdinalIgnoreCase) ?? false)
                || (pet.Customer?.FullName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ?? false);

            string selectedType = (PetTypeFilter.SelectedItem as ComboBoxItem)
                ?.Content?.ToString() ?? "All Pets";
            bool matchesType = selectedType == "All Pets"
                || string.Equals(pet.PetType?.TypeName, selectedType, StringComparison.OrdinalIgnoreCase);

            return matchesSearch && matchesType;
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            RefreshPetView();
        }

        private void PetTypeFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            RefreshPetView();
        }

        private void PetSectionsTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ReferenceEquals(e.Source, PetSectionsTabControl))
                RefreshPetView();
        }

        private void RefreshPetView()
        {
            if (_petView is null)
                return;

            _petView.Refresh();
            UpdateEmptyMessage();
        }

        private void UpdateEmptyMessage()
        {
            EmptyMessage.Text = "No pets found.";
            EmptyMessage.Visibility = _petView?.IsEmpty == true
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        private void PetPage_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter || Keyboard.Modifiers != ModifierKeys.None
                || PetTypeFilter.IsKeyboardFocusWithin || PetSectionsTabControl.IsKeyboardFocusWithin)
                return;

            e.Handled = true;
            AddPet_Click(this, new RoutedEventArgs());
        }

        private void AddPet_Click(object sender, RoutedEventArgs e)
        {
            var dialog = CreatePetEditor();
            if (dialog is null || dialog.ShowDialog() != true)
                return;

            try
            {
                _context.Pets.Add(dialog.Pet);
                _context.SaveChanges();
                LoadPets();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to add pet: {ex.Message}", "Save Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EditPet_Click(object sender, RoutedEventArgs e)
        {
            e.Handled = true;
            if (GetPet(sender) is not { } pet)
                return;

            var dialog = CreatePetEditor(pet);
            if (dialog is null || dialog.ShowDialog() != true)
                return;

            try
            {
                var trackedPet = _context.Pets.Find(pet.PetId)
                    ?? throw new InvalidOperationException("The pet no longer exists.");
                CopyPetValues(dialog.Pet, trackedPet);
                _context.SaveChanges();
                LoadPets();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to update pet: {ex.Message}", "Update Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeletePet_Click(object sender, RoutedEventArgs e)
        {
            e.Handled = true;
            if (GetPet(sender) is not { } pet)
                return;
            if (MessageBox.Show($"Delete '{pet.PetName}'? This cannot be undone.",
                    "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;

            try
            {
                if (_context.Appointments.Any(appointment => appointment.PetId == pet.PetId))
                {
                    MessageBox.Show("This pet is linked to appointment history and cannot be deleted.",
                        "Cannot Delete Pet", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var trackedPet = _context.Pets.Find(pet.PetId)
                    ?? throw new InvalidOperationException("The pet no longer exists.");
                _context.Pets.Remove(trackedPet);
                _context.SaveChanges();
                LoadPets();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to delete pet: {ex.Message}", "Delete Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private PetEditorWindow? CreatePetEditor(Pet? pet = null)
        {
            var customers = _context.Customers.AsNoTracking()
                .OrderBy(customer => customer.FullName).ToList();
            if (customers.Count == 0)
            {
                MessageBox.Show("Add/register a customer before adding a pet.", "No Customers",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return null;
            }

            var petTypes = _context.PetTypes.AsNoTracking()
                .OrderBy(type => type.TypeName).ToList();
            if (petTypes.Count == 0)
            {
                MessageBox.Show("No pet types are available. Restart the application to initialize them.",
                    "No Pet Types", MessageBoxButton.OK, MessageBoxImage.Error);
                return null;
            }

            return new PetEditorWindow(customers, petTypes, pet)
            {
                Owner = Window.GetWindow(this)
            };
        }

        private static void CopyPetValues(Pet source, Pet destination)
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

        private static Pet? GetPet(object sender) =>
            (sender as FrameworkElement)?.DataContext as Pet;

        private void ViewDetails_Click(object sender, RoutedEventArgs e)
        {
            e.Handled = true;
            if (GetPet(sender) is { } pet)
                OpenPetDetails(pet);
        }

        private void PetCard_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (sender is FrameworkElement { DataContext: Pet pet })
                OpenPetDetails(pet);
        }

        private void OpenPetDetails(Pet pet)
        {
            bool canChangeStatus = _user.Role.CanManageEmployees()
                || (_context.Employees.Any(employee => employee.UserId == _user.UserId
                    && (employee.Position == "Groomer" || employee.Position == "Grooming")));
            var window = new PetDetailWindow(pet, _context, canChangeStatus)
            {
                Owner = Window.GetWindow(this)
            };
            window.ShowDialog();
            LoadPets();
        }
    }
}
