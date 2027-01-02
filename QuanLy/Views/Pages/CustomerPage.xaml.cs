using Microsoft.EntityFrameworkCore;
using QuanLy.Data;
using QuanLy.Models;
using QuanLy.Views;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace QuanLy.Views.Pages
{
    public partial class CustomerPage : Page
    {
        private readonly AppDbContext _context;
        private List<Customer> _customers = new();
        private ICollectionView? _customerView;

        public CustomerPage(AppDbContext context)
        {
            InitializeComponent();
            _context = context;
            PreviewKeyDown += CustomerPage_PreviewKeyDown;
            Loaded += CustomerPage_Loaded;
        }

        private void CustomerPage_Loaded(object sender, RoutedEventArgs e)
        {
            Loaded -= CustomerPage_Loaded;
            LoadCustomers();
        }

        private void LoadCustomers()
        {
            try
            {
                _customers = _context.Customers.AsNoTracking()
                    .OrderBy(customer => customer.FullName).ToList();
                _customerView = CollectionViewSource.GetDefaultView(_customers);
                _customerView.Filter = CustomerMatchesSearch;
                CustomersGrid.ItemsSource = _customerView;
                UpdateCount();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to load customers: {ex.Message}", "Customer List Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool CustomerMatchesSearch(object item)
        {
            if (item is not Customer customer)
                return false;
            string search = SearchTextBox.Text.Trim();
            return string.IsNullOrEmpty(search)
                || customer.FullName.Contains(search, StringComparison.OrdinalIgnoreCase)
                || customer.Phone.Contains(search, StringComparison.OrdinalIgnoreCase)
                || (customer.Email?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false);
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            _customerView?.Refresh();
            UpdateCount();
        }

        private void CustomerPage_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key != System.Windows.Input.Key.Enter
                || System.Windows.Input.Keyboard.Modifiers != System.Windows.Input.ModifierKeys.None)
                return;

            e.Handled = true;
            Add_Click(this, new RoutedEventArgs());
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new CustomerEditorWindow(context: _context)
            {
                Owner = Window.GetWindow(this)
            };
            if (dialog.ShowDialog() == true)
                LoadCustomers();
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Clear();
            LoadCustomers();
        }

        private void UpdateCount() =>
            CustomerCountText.Text = _customerView is null ? "" : $"({_customerView.Cast<object>().Count()} shown)";

        private void ViewCustomer_Click(object sender, RoutedEventArgs e)
        {
            if (GetCustomer(sender) is not { } customer)
                return;
            new CustomerEditorWindow(customer, isReadOnly: true)
            {
                Owner = Window.GetWindow(this)
            }.ShowDialog();
        }

        private void EditCustomer_Click(object sender, RoutedEventArgs e)
        {
            if (GetCustomer(sender) is not { } customer)
                return;
            var dialog = new CustomerEditorWindow(customer, context: _context)
            {
                Owner = Window.GetWindow(this)
            };
            if (dialog.ShowDialog() != true)
                return;

            try
            {
                var trackedCustomer = _context.Customers.Find(customer.CustomerId)
                    ?? throw new InvalidOperationException("The customer no longer exists.");
                trackedCustomer.FullName = dialog.CustomerName;
                trackedCustomer.Phone = dialog.Phone;
                trackedCustomer.Email = dialog.Email;
                _context.SaveChanges();
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to update customer: {ex.Message}", "Update Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteCustomer_Click(object sender, RoutedEventArgs e)
        {
            if (GetCustomer(sender) is not { } customer)
                return;
            if (MessageBox.Show($"Delete customer '{customer.FullName}'? This cannot be undone.",
                    "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;

            try
            {
                if (_context.Pets.Any(pet => pet.CustomerId == customer.CustomerId))
                {
                    MessageBox.Show("This customer has registered pets. Reassign or delete those pets first.",
                        "Cannot Delete Customer", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (_context.Appointments.Any(appointment => appointment.CustomerId == customer.CustomerId))
                {
                    MessageBox.Show("This customer has appointment history and cannot be deleted.",
                        "Cannot Delete Customer", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                using var transaction = _context.Database.BeginTransaction();
                var trackedCustomer = _context.Customers.Find(customer.CustomerId)
                    ?? throw new InvalidOperationException("The customer no longer exists.");
                int? userId = trackedCustomer.UserId;
                _context.Customers.Remove(trackedCustomer);
                _context.SaveChanges();

                if (userId.HasValue)
                {
                    var user = _context.Users.Find(userId.Value);
                    if (user is not null)
                    {
                        _context.Users.Remove(user);
                        _context.SaveChanges();
                    }
                }
                transaction.Commit();
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to delete customer: {ex.Message}", "Delete Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CustomersGrid_MouseDoubleClick(object sender, RoutedEventArgs e)
        {
            if (CustomersGrid.SelectedItem is Customer customer)
            {
                var dialog = new CustomerEditorWindow(customer, context: _context)
                {
                    Owner = Window.GetWindow(this)
                };
                if (dialog.ShowDialog() == true)
                    LoadCustomers();
            }
        }

        private static Customer? GetCustomer(object sender) =>
            (sender as FrameworkElement)?.DataContext as Customer;
    }
}
