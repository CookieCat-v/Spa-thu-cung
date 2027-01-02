using Microsoft.EntityFrameworkCore;
using QuanLy.Data;
using QuanLy.Models;
using QuanLy.Services;
using System.Text.RegularExpressions;
using System.Windows;

namespace QuanLy.Views
{
    public partial class AccountProfileWindow : Window
    {
        private readonly AppDbContext _context;
        private readonly User _user;

        public AccountProfileWindow(AppDbContext context, User user)
        {
            InitializeComponent();
            _context = context;
            _user = user;
            var trackedUser = context.Users.AsNoTracking().FirstOrDefault(item => item.UserId == user.UserId);
            UsernameTextBox.Text = trackedUser?.Username ?? user.Username;

            if (user.Role == UserRole.Customer)
            {
                var customer = context.Customers.AsNoTracking().FirstOrDefault(item => item.UserId == user.UserId);
                FullNameTextBox.Text = customer?.FullName ?? string.Empty;
                PhoneTextBox.Text = customer?.Phone ?? string.Empty;
                EmailTextBox.Text = customer?.Email ?? string.Empty;
                AddressLabel.Visibility = Visibility.Collapsed;
                AddressTextBox.Visibility = Visibility.Collapsed;
            }
            else
            {
                var employee = context.Employees.AsNoTracking().FirstOrDefault(item => item.UserId == user.UserId);
                FullNameTextBox.Text = employee?.FullName ?? string.Empty;
                PhoneTextBox.Text = employee?.Phone ?? string.Empty;
                AddressTextBox.Text = employee?.Address ?? string.Empty;
                EmailTextBox.Text = employee?.Email ?? string.Empty;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text.Trim();
            string fullName = FullNameTextBox.Text.Trim();
            string phone = PhoneTextBox.Text.Trim();
            string password = PasswordBox.Password;

            if (username.Length < 4)
            {
                MessageBox.Show("Username must contain at least 4 characters.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                UsernameTextBox.Focus();
                return;
            }
            if (fullName.Length < 2)
            {
                MessageBox.Show("Enter your full name.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                FullNameTextBox.Focus();
                return;
            }
            if (!Regex.IsMatch(phone, @"^[0-9]{9,15}$"))
            {
                MessageBox.Show("Phone must contain 9 to 15 digits.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                PhoneTextBox.Focus();
                return;
            }
            if (!string.IsNullOrEmpty(password) && password.Length < 8)
            {
                MessageBox.Show("Password must contain at least 8 characters.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                PasswordBox.Focus();
                return;
            }
            if (password != ConfirmPasswordBox.Password)
            {
                MessageBox.Show("New password and confirmation do not match.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                ConfirmPasswordBox.Focus();
                return;
            }

            try
            {
                if (_context.Users.Any(user => user.Username == username && user.UserId != _user.UserId))
                    throw new InvalidOperationException("This username is already in use.");

                using var transaction = _context.Database.BeginTransaction();
                var trackedUser = _context.Users.Find(_user.UserId)
                    ?? throw new InvalidOperationException("The account no longer exists.");
                trackedUser.Username = username;
                if (!string.IsNullOrEmpty(password))
                    trackedUser.PasswordHash = PasswordHasher.HashPassword(password);

                if (_user.Role == UserRole.Customer)
                {
                    var customer = _context.Customers.FirstOrDefault(item => item.UserId == _user.UserId);
                    if (customer is null)
                        throw new InvalidOperationException("The customer profile no longer exists.");
                    customer.FullName = fullName;
                    customer.Phone = phone;
                    customer.Email = string.IsNullOrWhiteSpace(EmailTextBox.Text) ? null : EmailTextBox.Text.Trim();
                }
                else
                {
                    var employee = _context.Employees.FirstOrDefault(item => item.UserId == _user.UserId);
                    if (employee is null)
                        throw new InvalidOperationException("The employee profile no longer exists.");
                    employee.FullName = fullName;
                    employee.Phone = phone;
                    employee.Address = string.IsNullOrWhiteSpace(AddressTextBox.Text) ? null : AddressTextBox.Text.Trim();
                    employee.Email = string.IsNullOrWhiteSpace(EmailTextBox.Text) ? null : EmailTextBox.Text.Trim();
                    employee.IsActive = trackedUser.IsActive;
                }

                _context.SaveChanges();
                transaction.Commit();
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to update your account: {ex.Message}", "Account Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
