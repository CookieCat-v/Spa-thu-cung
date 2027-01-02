using Microsoft.EntityFrameworkCore;
using QuanLy.Data;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using QuanLy.Models;
using QuanLy.Services;

namespace QuanLy.Views
{
    public partial class EmployeeEditorWindow : Window
    {
        public string Username => UsernameTextBox.Text.Trim();
        public string Password => PasswordBox.Password;
        public string FullName => FullNameTextBox.Text.Trim();
        public string Phone => PhoneTextBox.Text.Trim();
        public string? Email => string.IsNullOrWhiteSpace(EmailTextBox.Text) ? null : EmailTextBox.Text.Trim();
        public string? Address => string.IsNullOrWhiteSpace(AddressTextBox.Text) ? null : AddressTextBox.Text.Trim();
        public string? Position => (PositionComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content?.ToString();
        public UserRole AccountRole => AccountRoleComboBox.SelectedItem is UserRole role
            ? role
            : UserRole.Employee;
        public DateTime? HireDate => HireDatePicker.SelectedDate;
        public bool IsActive => IsActiveCheckBox.IsChecked == true;

        private readonly AppDbContext? _context;
        private readonly Employee? _employee;

        public EmployeeEditorWindow(Employee? employee = null, User? user = null, bool readOnly = false, AppDbContext? context = null)
        {
            InitializeComponent();
            _context = context;
            _employee = employee;
            TitleText.Text = readOnly ? "Employee Details" : employee is null ? "Add Employee" : "Edit Employee";
            PasswordHint.Visibility = employee is null ? Visibility.Visible : Visibility.Visible;

            UsernameTextBox.Text = user?.Username ?? string.Empty;
            FullNameTextBox.Text = employee?.FullName ?? string.Empty;
            PhoneTextBox.Text = employee?.Phone ?? string.Empty;
            EmailTextBox.Text = employee?.Email ?? string.Empty;
            AddressTextBox.Text = employee?.Address ?? string.Empty;
            AccountRoleComboBox.ItemsSource = Enum.GetValues<UserRole>()
                .Where(role => role != UserRole.Customer);
            AccountRoleComboBox.SelectedItem = user?.Role ?? UserRole.Employee;
            PositionComboBox.SelectedItem = employee?.Position is null
                ? null
                : PositionComboBox.Items
                    .OfType<System.Windows.Controls.ComboBoxItem>()
                    .FirstOrDefault(item =>
                        string.Equals(item.Content?.ToString(), employee.Position,
                            StringComparison.OrdinalIgnoreCase));
            if (PositionComboBox.SelectedItem is null && !string.IsNullOrWhiteSpace(employee?.Position))
            {
                PositionComboBox.Items.Add(new System.Windows.Controls.ComboBoxItem
                {
                    Content = employee.Position
                });
                PositionComboBox.SelectedIndex = PositionComboBox.Items.Count - 1;
            }
            HireDatePicker.SelectedDate = employee?.HireDate;
            IsActiveCheckBox.IsChecked = employee?.IsActive ?? user?.IsActive ?? true;

            if (readOnly)
            {
                UsernameTextBox.IsReadOnly = true;
                PasswordBox.IsEnabled = false;
                PasswordHint.Visibility = Visibility.Collapsed;
                FullNameTextBox.IsReadOnly = true;
                PhoneTextBox.IsReadOnly = true;
                AddressTextBox.IsReadOnly = true;
                AccountRoleComboBox.IsEnabled = false;
                PositionComboBox.IsEnabled = false;
                HireDatePicker.IsEnabled = false;
                IsActiveCheckBox.IsEnabled = false;
                SaveButton.Visibility = Visibility.Collapsed;
            }

            DeleteButton.Visibility = readOnly || context is null || employee is null
                ? Visibility.Collapsed
                : Visibility.Visible;

            if (employee is null)
                HireDatePicker.SelectedDate = DateTime.Now.Date;
        }

        private void EmployeeEditorWindow_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            KeyboardFormBehavior.HandleEnter(e,
                new Control[]
                {
                    UsernameTextBox, PasswordBox, FullNameTextBox, PhoneTextBox,
                    AddressTextBox, AccountRoleComboBox, PositionComboBox, HireDatePicker, IsActiveCheckBox
                },
                () => SaveButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)));
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (Username.Length < 4)
            {
                ShowValidation("Username must contain at least 4 characters.", UsernameTextBox);
                return;
            }
            if (string.IsNullOrWhiteSpace(FullName) || FullName.Length < 2)
            {
                ShowValidation("Enter the employee's full name.", FullNameTextBox);
                return;
            }
            if (!Regex.IsMatch(Phone, @"^[0-9]{9,15}$"))
            {
                ShowValidation("Phone must contain 9 to 15 digits.", PhoneTextBox);
                return;
            }
            if (!string.IsNullOrEmpty(Password) && Password.Length < 8)
            {
                ShowValidation("Password must contain at least 8 characters.", PasswordBox);
                return;
            }
            if (PositionComboBox.SelectedItem is null)
            {
                ShowValidation("Please select a position.", PositionComboBox);
                return;
            }

            if (_context is not null && _employee is not null)
            {
                try
                {
                    if (_context.Users.Any(user =>
                        user.Username == Username && user.UserId != (_employee.UserId ?? 0)))
                        throw new InvalidOperationException("This username already exists.");

                    using var transaction = _context.Database.BeginTransaction();
                    var employee = _context.Employees.Find(_employee.EmployeeId);
                    if (employee is null)
                        throw new InvalidOperationException("The employee no longer exists.");

                    var user = employee.UserId.HasValue
                        ? _context.Users.Find(employee.UserId.Value)
                        : null;
                    if (user is null)
                    {
                        user = new User
                        {
                            Username = Username,
                            PasswordHash = PasswordHasher.HashPassword(
                                string.IsNullOrEmpty(Password) ? "12345678" : Password),
                            Role = AccountRole,
                            IsActive = IsActive
                        };
                        _context.Users.Add(user);
                        _context.SaveChanges();
                        employee.UserId = user.UserId;
                    }
                    else
                    {
                        user.Username = Username;
                        user.Role = AccountRole;
                        user.IsActive = IsActive;
                        if (!string.IsNullOrEmpty(Password))
                            user.PasswordHash = PasswordHasher.HashPassword(Password);
                    }

                    employee.FullName = FullName;
                    employee.Phone = Phone;
                    employee.Email = Email;
                    employee.Address = Address;
                    employee.Position = Position;
                    employee.HireDate = HireDate;
                    employee.IsActive = IsActive;
                    _context.SaveChanges();
                    transaction.Commit();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Unable to update employee: {ex.Message}", "Update Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }

            DialogResult = true;
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (_context is null || _employee is null)
                return;
            if (MessageBox.Show($"Delete employee '{FullNameTextBox.Text.Trim()}' and their login account?",
                    "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;

            try
            {
                using var transaction = _context.Database.BeginTransaction();
                var employee = _context.Employees.Find(_employee.EmployeeId);
                if (employee is null)
                    return;

                var user = employee.UserId.HasValue
                    ? _context.Users.Find(employee.UserId.Value)
                    : null;
                _context.Employees.Remove(employee);
                _context.SaveChanges();

                if (user is not null)
                {
                    _context.Users.Remove(user);
                    _context.SaveChanges();
                }
                transaction.Commit();
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to delete employee: {ex.Message}", "Delete Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private static void ShowValidation(string message, FrameworkElement control)
        {
            MessageBox.Show(message, "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
            control.Focus();
        }
    }
}
