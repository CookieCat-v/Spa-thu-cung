using System.Text.RegularExpressions;
using System.Windows;
using QuanLy.Models;

namespace QuanLy.Views
{
    public partial class EmployeeEditorWindow : Window
    {
        public string Username => UsernameTextBox.Text.Trim();
        public string Password => PasswordBox.Password;
        public string FullName => FullNameTextBox.Text.Trim();
        public string Phone => PhoneTextBox.Text.Trim();
        public string? Address => string.IsNullOrWhiteSpace(AddressTextBox.Text) ? null : AddressTextBox.Text.Trim();
        public string? Position => string.IsNullOrWhiteSpace(PositionTextBox.Text) ? null : PositionTextBox.Text.Trim();
        public DateTime? HireDate => HireDatePicker.SelectedDate;
        public bool IsActive => IsActiveCheckBox.IsChecked == true;

        public EmployeeEditorWindow(Employee? employee = null, User? user = null, bool readOnly = false)
        {
            InitializeComponent();
            TitleText.Text = readOnly ? "Employee Details" : employee is null ? "Add Employee" : "Edit Employee";
            PasswordHint.Visibility = employee is null ? Visibility.Visible : Visibility.Visible;

            UsernameTextBox.Text = user?.Username ?? string.Empty;
            FullNameTextBox.Text = employee?.FullName ?? string.Empty;
            PhoneTextBox.Text = employee?.Phone ?? string.Empty;
            AddressTextBox.Text = employee?.Address ?? string.Empty;
            PositionTextBox.Text = employee?.Position ?? string.Empty;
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
                PositionTextBox.IsReadOnly = true;
                HireDatePicker.IsEnabled = false;
                IsActiveCheckBox.IsEnabled = false;
                SaveButton.Visibility = Visibility.Collapsed;
            }

            if (employee is null)
                HireDatePicker.SelectedDate = DateTime.Now.Date;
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

            DialogResult = true;
        }

        private static void ShowValidation(string message, FrameworkElement control)
        {
            MessageBox.Show(message, "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
            control.Focus();
        }
    }
}
