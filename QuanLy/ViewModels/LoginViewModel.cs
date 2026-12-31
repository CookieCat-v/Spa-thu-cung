
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Text.RegularExpressions;
using QuanLy.Commands;
using QuanLy.Models;
using QuanLy.Services;

namespace QuanLy.ViewModels
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        private readonly AuthenticationService _authService;
        private readonly RegistrationService _registrationService;

        // ================= EVENTS =================

        public event Action<User>? EmployeeLoginSuccess;
        public event Action<Customer>? CustomerLoginSuccess;
        public event Action? RegisterSuccess;

        // ================= EMPLOYEE LOGIN =================

        private string _username = "";
        private string _password = "";

        public string Username
        {
            get => _username;
            set
            {
                _username = value;
                OnPropertyChanged();
                EmployeeLoginCommand.RaiseCanExecuteChanged();
            }
        }

        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged();
                EmployeeLoginCommand.RaiseCanExecuteChanged();
            }
        }

        // ================= CUSTOMER LOGIN =================

        private string _customerUsername = "";
        private string _customerPassword = "";

        public string CustomerUsername
        {
            get => _customerUsername;
            set
            {
                _customerUsername = value;
                OnPropertyChanged();
                CustomerLoginCommand.RaiseCanExecuteChanged();
            }
        }

        public string CustomerPassword
        {
            get => _customerPassword;
            set
            {
                _customerPassword = value;
                OnPropertyChanged();
                CustomerLoginCommand.RaiseCanExecuteChanged();
            }
        }

        // ================= CUSTOMER REGISTER =================

        private string _registerFullName = "";
        private string _registerPhone = "";
        private string _registerEmail = "";
        private string _registerUsername = "";
        private string _registerPassword = "";
        private string _confirmPassword = "";

        public string RegisterFullName
        {
            get => _registerFullName;
            set
            {
                _registerFullName = value;
                OnPropertyChanged();
                RegisterCommand.RaiseCanExecuteChanged();
            }
        }

        public string RegisterPhone
        {
            get => _registerPhone;
            set
            {
                _registerPhone = value;
                OnPropertyChanged();
                RegisterCommand.RaiseCanExecuteChanged();
            }
        }

        public string RegisterEmail
        {
            get => _registerEmail;
            set
            {
                _registerEmail = value;
                OnPropertyChanged();
                RegisterCommand.RaiseCanExecuteChanged();
            }
        }

        public string RegisterUsername
        {
            get => _registerUsername;
            set
            {
                _registerUsername = value;
                OnPropertyChanged();
                RegisterCommand.RaiseCanExecuteChanged();
            }
        }

        public string RegisterPassword
        {
            get => _registerPassword;
            set
            {
                _registerPassword = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(PasswordsMatch));
                RegisterCommand.RaiseCanExecuteChanged();
            }
        }

        public string ConfirmPassword
        {
            get => _confirmPassword;
            set
            {
                _confirmPassword = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(PasswordsMatch));
                RegisterCommand.RaiseCanExecuteChanged();
            }
        }

        // Dùng để hiển thị trạng thái xác nhận mật khẩu trên giao diện
        public bool PasswordsMatch =>
            !string.IsNullOrEmpty(RegisterPassword) &&
            RegisterPassword == ConfirmPassword;

        // ================= COMMANDS =================

        public AsyncRelayCommand EmployeeLoginCommand { get; }
        public AsyncRelayCommand CustomerLoginCommand { get; }
        public AsyncRelayCommand RegisterCommand { get; }

        // Giữ tên command tương thích với XAML tab Employee trước đó
        public ICommand LoginCommand => EmployeeLoginCommand;

        public LoginViewModel(
            AuthenticationService authService,
            RegistrationService registrationService)
        {
            _authService = authService;
            _registrationService = registrationService;

            EmployeeLoginCommand = new AsyncRelayCommand(
                LoginEmployeeAsync,
                CanLoginEmployee
            );

            CustomerLoginCommand = new AsyncRelayCommand(
                LoginCustomerAsync,
                CanLoginCustomer
            );

            RegisterCommand = new AsyncRelayCommand(
                RegisterCustomerAsync,
                CanRegister
            );
        }

        // ================= EMPLOYEE LOGIN =================

        private bool CanLoginEmployee()
        {
            return !string.IsNullOrWhiteSpace(Username)
                && !string.IsNullOrWhiteSpace(Password);
        }

        private async Task LoginEmployeeAsync()
        {
            try
            {
                // Giả sử AuthenticationService.Login trả về User?
                User? user = await _authService.Login(
       Username.Trim(),
       Password
   );

                if (user == null)
                {
                    MessageBox.Show(
                        "Username hoặc Password không chính xác.",
                        "Login Failed",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning
                    );

                    return;
                }

                // Không cho Customer đăng nhập qua tab Employee
                if (user.Role == UserRole.Customer)
                {
                    MessageBox.Show(
                        "Vui lòng sử dụng tab Customer Login.",
                        "Access Denied",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning
                    );

                    return;
                }

                if (!user.IsActive)
                {
                    MessageBox.Show(
                        "Tài khoản đã bị vô hiệu hóa.",
                        "Login Failed",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning
                    );

                    return;
                }

                EmployeeLoginSuccess?.Invoke(user);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Đã xảy ra lỗi khi đăng nhập: {ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }

            return;
        }

        // ================= CUSTOMER LOGIN =================

        private bool CanLoginCustomer()
        {
            return !string.IsNullOrWhiteSpace(CustomerUsername)
                && !string.IsNullOrWhiteSpace(CustomerPassword);
        }

        private async Task LoginCustomerAsync()
        {
            try
            {
                var result = await _authService.LoginCustomerAsync(
                    CustomerUsername.Trim(),
                    CustomerPassword
                );

                if (!result.Success)
                {
                    MessageBox.Show(
                        result.Message,
                        "Login Failed",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning
                    );

                    return;
                }

                CustomerLoginSuccess?.Invoke(result.Customer!);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Đã xảy ra lỗi khi đăng nhập: {ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }

        // ================= CUSTOMER REGISTER =================

        private bool CanRegister()
        {
            return !string.IsNullOrWhiteSpace(RegisterFullName)
                && !string.IsNullOrWhiteSpace(RegisterPhone)
                && !string.IsNullOrWhiteSpace(RegisterUsername)
                && !string.IsNullOrWhiteSpace(RegisterPassword)
                && !string.IsNullOrWhiteSpace(ConfirmPassword);
        }

        private async Task RegisterCustomerAsync()
        {
            // Kiểm tra dữ liệu
            if (RegisterFullName.Trim().Length < 2)
            {
                ShowWarning("Họ tên phải có ít nhất 2 ký tự.");
                return;
            }

            if (!Regex.IsMatch(RegisterPhone.Trim(), @"^[0-9]{9,15}$"))
            {
                ShowWarning("Số điện thoại không hợp lệ.");
                return;
            }

            if (!string.IsNullOrWhiteSpace(RegisterEmail) &&
                !Regex.IsMatch(
                    RegisterEmail.Trim(),
                    @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                ShowWarning("Email không hợp lệ.");
                return;
            }

            if (RegisterUsername.Trim().Length < 4)
            {
                ShowWarning("Username phải có ít nhất 4 ký tự.");
                return;
            }

            if (RegisterPassword.Length < 8)
            {
                ShowWarning("Password phải có ít nhất 8 ký tự.");
                return;
            }

            if (!PasswordsMatch)
            {
                ShowWarning("Confirm Password không khớp.");
                return;
            }

            try
            {
                var result =
                    await _registrationService.RegisterCustomerAsync(
                        RegisterUsername.Trim(),
                        RegisterPassword,
                        RegisterFullName.Trim(),
                        RegisterPhone.Trim(),
                        string.IsNullOrWhiteSpace(RegisterEmail)
                            ? null
                            : RegisterEmail.Trim()
                    );

                MessageBox.Show(
                    result.Message,
                    result.Success ? "Success" : "Registration Failed",
                    MessageBoxButton.OK,
                    result.Success
                        ? MessageBoxImage.Information
                        : MessageBoxImage.Warning
                );

                if (result.Success)
                {
                    ClearRegisterFields();
                    RegisterSuccess?.Invoke();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Đã xảy ra lỗi khi đăng ký: {ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }

        // ================= HELPER METHODS =================

        private void ClearRegisterFields()
        {
            RegisterFullName = "";
            RegisterPhone = "";
            RegisterEmail = "";
            RegisterUsername = "";
            RegisterPassword = "";
            ConfirmPassword = "";
        }

        private void ShowWarning(string message)
        {
            MessageBox.Show(
                message,
                "Invalid Information",
                MessageBoxButton.OK,
                MessageBoxImage.Warning
            );
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(
            [CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName)
            );
        }
    }
}
