using Microsoft.EntityFrameworkCore;
using QuanLy.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using QuanLy.Models;
using QuanLy.Services;

namespace QuanLy.Views
{
    public partial class CustomerEditorWindow : Window
    {
        private readonly AppDbContext? _context;
        private readonly Customer? _customer;
        public bool DeletionCompleted { get; private set; }

        public CustomerEditorWindow(Customer? customer = null, bool isReadOnly = false, AppDbContext? context = null)
        {
            InitializeComponent();
            _context = context;
            _customer = customer;
            TitleText.Text = isReadOnly ? "Customer Details" : customer is null ? "Add Customer" : "Edit Customer";
            FullNameTextBox.Text = customer?.FullName ?? string.Empty;
            PhoneTextBox.Text = customer?.Phone ?? string.Empty;
            EmailTextBox.Text = customer?.Email ?? string.Empty;
            FullNameTextBox.IsReadOnly = isReadOnly;
            PhoneTextBox.IsReadOnly = isReadOnly;
            EmailTextBox.IsReadOnly = isReadOnly;
            SaveButton.Visibility = isReadOnly ? Visibility.Collapsed : Visibility.Visible;
            PasswordResetPanel.Visibility = isReadOnly || context is null || customer is null || customer.UserId is null
                ? Visibility.Collapsed
                : Visibility.Visible;
            DeleteButton.Visibility = isReadOnly || context is null || customer is null || customer.CustomerId <= 0
                ? Visibility.Collapsed
                : Visibility.Visible;
        }

        public string CustomerName => FullNameTextBox.Text.Trim();
        public string Phone => PhoneTextBox.Text.Trim();
        public string? Email => string.IsNullOrWhiteSpace(EmailTextBox.Text)
            ? null
            : EmailTextBox.Text.Trim();

        private void CustomerEditorWindow_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            KeyboardFormBehavior.HandleEnter(e,
                new Control[] { FullNameTextBox, PhoneTextBox, EmailTextBox },
                () => SaveButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)));
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(CustomerName))
            {
                MessageBox.Show("Please enter the customer's name.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                FullNameTextBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(Phone) || Phone.Length > 15)
            {
                MessageBox.Show("Enter a phone number containing 1 to 15 characters.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                PhoneTextBox.Focus();
                return;
            }

            if (_context is not null)
            {
                try
                {
                    if (_customer is null)
                    {
                        _context.Customers.Add(new Customer
                        {
                            FullName = CustomerName,
                            Phone = Phone,
                            Email = Email,
                            CreatedAt = DateTime.Now
                        });
                    }
                    else
                    {
                        var tracked = _context.Customers.Find(_customer.CustomerId);
                        if (tracked is null)
                            throw new InvalidOperationException("The customer no longer exists.");
                        tracked.FullName = CustomerName;
                        tracked.Phone = Phone;
                        tracked.Email = Email;
                    }
                    if (!string.IsNullOrEmpty(NewPasswordBox.Password)
                        && _customer?.UserId is int userId)
                    {
                        if (NewPasswordBox.Password.Length < 8)
                            throw new InvalidOperationException("The new password must contain at least 8 characters.");
                        if (NewPasswordBox.Password != ConfirmPasswordBox.Password)
                            throw new InvalidOperationException("Password confirmation does not match.");
                        var customerUser = _context.Users.Find(userId)
                            ?? throw new InvalidOperationException("The customer login account no longer exists.");
                        customerUser.PasswordHash = PasswordHasher.HashPassword(NewPasswordBox.Password);
                    }
                    _context.SaveChanges();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Unable to save customer: {ex.Message}", "Save Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }

            DialogResult = true;
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (_context is null || _customer is null)
                return;
            if (MessageBox.Show($"Delete customer '{_customer.FullName}'? This cannot be undone.",
                    "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;

            try
            {
                if (_context.Pets.Any(pet => pet.CustomerId == _customer.CustomerId))
                {
                    MessageBox.Show("This customer has registered pets. Reassign or delete those pets first.",
                        "Cannot Delete Customer", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                if (_context.Appointments.Any(appointment => appointment.CustomerId == _customer.CustomerId))
                {
                    MessageBox.Show("This customer has appointment history and cannot be deleted.",
                        "Cannot Delete Customer", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                using var transaction = _context.Database.BeginTransaction();
                var tracked = _context.Customers.Find(_customer.CustomerId);
                if (tracked is null)
                    return;
                int? userId = tracked.UserId;
                _context.Customers.Remove(tracked);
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
                DeletionCompleted = true;
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to delete customer: {ex.Message}", "Delete Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
