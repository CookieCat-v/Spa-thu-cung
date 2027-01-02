using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using MaterialDesignThemes.Wpf;
using Microsoft.Extensions.DependencyInjection;
using QuanLy.Models;
using QuanLy.Services;

namespace QuanLy.Views
{
    public partial class EmployeeDialogWindow : Window
    {
        private readonly IServiceProvider _services;
        private readonly User _currentUser;
        private readonly EmployeeListItem? _editingEmployee;

        public EmployeeDialogWindow(
            IServiceProvider services,
            User currentUser,
            EmployeeListItem? editingEmployee = null)
        {
            InitializeComponent();
            _services = services;
            _currentUser = currentUser;
            _editingEmployee = editingEmployee;

            PositionBox.ItemsSource = EmployeeService.Positions;

            if (_editingEmployee == null)
            {
                Title = "Thêm nhân viên";
                TitleText.Text = "Thêm nhân viên";
                PositionBox.SelectedItem = EmployeeService.PositionGroomer;
                HireDatePicker.SelectedDate = DateTime.Today;
                StatusPanel.Visibility = Visibility.Collapsed;
            }
            else
            {
                Title = "Sửa thông tin nhân viên";
                TitleText.Text = "Sửa thông tin nhân viên";
                FullNameBox.Text = _editingEmployee.FullName;
                PhoneBox.Text = _editingEmployee.Phone;
                AddressBox.Text = _editingEmployee.Address ?? string.Empty;
                PositionBox.SelectedItem = EmployeeService.Positions.Contains(_editingEmployee.Position)
                    ? _editingEmployee.Position
                    : EmployeeService.PositionGroomer;
                HireDatePicker.SelectedDate = _editingEmployee.HireDate;
                UsernameBox.Text = _editingEmployee.Username ?? string.Empty;

                ConfigureStatusPanel(_editingEmployee.IsActive);
            }

            UpdateAccountPanel();
        }

        private void ConfigureStatusPanel(bool isActive)
        {
            StatusPanel.Visibility = Visibility.Visible;
            if (isActive)
            {
                CurrentStatusText.Text = "Đang hoạt động";
                CurrentStatusText.Foreground = new SolidColorBrush(Color.FromRgb(46, 125, 50));
                ToggleActiveButton.Content = "Ngừng hoạt động";
                ToggleActiveButton.Foreground = new SolidColorBrush(Color.FromRgb(198, 40, 40));
                ToggleActiveButton.BorderBrush = new SolidColorBrush(Color.FromRgb(198, 40, 40));
            }
            else
            {
                CurrentStatusText.Text = "Ngừng hoạt động";
                CurrentStatusText.Foreground = new SolidColorBrush(Color.FromRgb(198, 40, 40));
                ToggleActiveButton.Content = "Kích hoạt lại";
                ToggleActiveButton.Foreground = new SolidColorBrush(Color.FromRgb(46, 125, 50));
                ToggleActiveButton.BorderBrush = new SolidColorBrush(Color.FromRgb(46, 125, 50));
            }
        }

        private void PositionBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateAccountPanel();
        }

        private void UpdateAccountPanel()
        {
            string? position = PositionBox.SelectedItem as string;
            bool requiresAccount = EmployeeService.RequiresAccount(position);
            AccountPanel.Visibility = requiresAccount ? Visibility.Visible : Visibility.Collapsed;

            bool hasExistingAccount = _editingEmployee?.UserId.HasValue == true;
            if (hasExistingAccount)
            {
                HintAssist.SetHint(PasswordInputBox, "Mật khẩu mới (tùy chọn)");
                PasswordHintText.Text = "Để trống nếu không muốn đổi mật khẩu.";
            }
            else
            {
                HintAssist.SetHint(PasswordInputBox, "Mật khẩu *");
                PasswordHintText.Text = "Bắt buộc nhập mật khẩu (tối thiểu 6 ký tự).";
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string position = PositionBox.SelectedItem as string ?? string.Empty;
            var request = new EmployeeSaveRequest
            {
                EmployeeId = _editingEmployee?.EmployeeId,
                FullName = FullNameBox.Text,
                Phone = PhoneBox.Text,
                Address = AddressBox.Text,
                Position = position,
                HireDate = HireDatePicker.SelectedDate,
                Username = UsernameBox.Text,
                Password = PasswordInputBox.Password
            };

            using var scope = _services.CreateScope();
            var employeeService = scope.ServiceProvider.GetRequiredService<EmployeeService>();
            var (success, message) = employeeService.SaveEmployee(request);

            if (!success)
            {
                MessageBox.Show(message, "Thông tin không hợp lệ", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBox.Show(message, "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
            Close();
        }

        private void ToggleActive_Click(object sender, RoutedEventArgs e)
        {
            if (_editingEmployee == null)
                return;

            using var scope = _services.CreateScope();
            var employeeService = scope.ServiceProvider.GetRequiredService<EmployeeService>();

            bool targetActive = !_editingEmployee.IsActive;

            if (!targetActive)
            {
                if (_editingEmployee.UserId.HasValue && _editingEmployee.UserId.Value == _currentUser.UserId)
                {
                    MessageBox.Show(
                        "Không thể ngừng hoạt động tài khoản đang đăng nhập.",
                        "Không thể thực hiện",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                var pendingAppointments = employeeService.GetUnfinishedAppointments(_editingEmployee.EmployeeId);
                if (pendingAppointments.Count > 0)
                {
                    var sb = new StringBuilder();
                    sb.AppendLine($"Nhân viên \"{_editingEmployee.FullName}\" đang còn {pendingAppointments.Count} lịch hẹn chưa hoàn thành:");
                    sb.AppendLine();

                    foreach (var appt in pendingAppointments.Take(8))
                    {
                        sb.AppendLine($"• #{appt.AppointmentId} - {appt.AppointmentDate:dd/MM/yyyy} - {appt.CustomerName} ({appt.Status})");
                    }

                    if (pendingAppointments.Count > 8)
                    {
                        sb.AppendLine($"• ... và {pendingAppointments.Count - 8} lịch hẹn khác.");
                    }

                    sb.AppendLine();
                    sb.AppendLine("Vui lòng phân công lại các lịch hẹn này cho nhân viên khác.");
                    sb.Append("Bạn vẫn muốn ngừng hoạt động nhân viên này ngay bây giờ?");

                    var confirm = MessageBox.Show(
                        sb.ToString(),
                        "Cảnh báo lịch hẹn chưa hoàn thành",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning);

                    if (confirm != MessageBoxResult.Yes)
                        return;
                }
                else
                {
                    var confirm = MessageBox.Show(
                        $"Bạn có chắc muốn ngừng hoạt động nhân viên \"{_editingEmployee.FullName}\"?\n\n" +
                        "Nhân viên sẽ không thể đăng nhập và không xuất hiện khi phân công. Các lịch hẹn cũ vẫn giữ nguyên tên.",
                        "Xác nhận ngừng hoạt động",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question);

                    if (confirm != MessageBoxResult.Yes)
                        return;
                }
            }

            var (success, message) = employeeService.SetActiveStatus(
                _editingEmployee.EmployeeId,
                targetActive,
                _currentUser.UserId);

            if (!success)
            {
                MessageBox.Show(message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBox.Show(message, "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
