using Microsoft.EntityFrameworkCore;
using QuanLy.Data;
using QuanLy.Models;
using QuanLy.Services;
using QuanLy.Views;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace QuanLy.Views.Pages
{
    public partial class AdminEmployeesPage : Page
    {
        private readonly AppDbContext _context;
        private readonly List<EmployeeRow> _rows = new();
        private ICollectionView? _view;

        public AdminEmployeesPage(AppDbContext context)
        {
            InitializeComponent();
            _context = context;
            PreviewKeyDown += AdminEmployeesPage_PreviewKeyDown;
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            _rows.Clear();
            var employees = _context.Employees.AsNoTracking()
                .OrderBy(employee => employee.FullName).ToList();
            var users = _context.Users.AsNoTracking()
                .Where(user => user.Role != UserRole.Customer)
                .ToDictionary(user => user.UserId);

            foreach (var employee in employees)
            {
                users.TryGetValue(employee.UserId ?? 0, out var user);
                _rows.Add(new EmployeeRow
                {
                    Employee = employee,
                    User = user,
                    Username = user?.Username ?? string.Empty,
                    Role = user?.Role.ToString() ?? UserRole.Employee.ToString(),
                    FullName = employee.FullName,
                    Phone = employee.Phone,
                    Position = employee.Position,
                    IsActive = employee.IsActive && (user?.IsActive ?? true)
                });
            }

            _view = CollectionViewSource.GetDefaultView(_rows);
            _view.Filter = MatchesSearch;
            EmployeesGrid.ItemsSource = _view;
        }

        private bool MatchesSearch(object item)
        {
            if (item is not EmployeeRow row)
                return false;
            string search = SearchTextBox.Text.Trim();
            return string.IsNullOrEmpty(search)
                || row.Username.Contains(search, StringComparison.OrdinalIgnoreCase)
                || row.FullName.Contains(search, StringComparison.OrdinalIgnoreCase)
                || row.Phone.Contains(search, StringComparison.OrdinalIgnoreCase)
                || (row.Position?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false);
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e) => _view?.Refresh();

        private void AdminEmployeesPage_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key != System.Windows.Input.Key.Enter
                || System.Windows.Input.Keyboard.Modifiers != System.Windows.Input.ModifierKeys.None)
                return;

            e.Handled = true;
            Add_Click(this, new RoutedEventArgs());
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new EmployeeEditorWindow
            {
                Owner = Window.GetWindow(this)
            };
            if (dialog.ShowDialog() != true)
                return;

            try
            {
                if (_context.Users.Any(user => user.Username == dialog.Username))
                    throw new InvalidOperationException("This username already exists.");

                using var transaction = _context.Database.BeginTransaction();
                var user = new User
                {
                    Username = dialog.Username,
                    PasswordHash = PasswordHasher.HashPassword(dialog.Password),
                    Role = dialog.AccountRole,
                    IsActive = dialog.IsActive
                };
                _context.Users.Add(user);
                _context.SaveChanges();

                _context.Employees.Add(new Employee
                {
                    UserId = user.UserId,
                    FullName = dialog.FullName,
                    Phone = dialog.Phone,
                    Address = dialog.Address,
                    Position = dialog.Position ?? "Clerk",
                    HireDate = dialog.HireDate,
                    IsActive = dialog.IsActive
                });
                _context.SaveChanges();
                transaction.Commit();
                LoadEmployees();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to create employee: {ex.Message}", "Employee Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void View_Click(object sender, RoutedEventArgs e)
        {
            if (GetRow(sender) is not { } row)
                return;
            var dialog = new EmployeeEditorWindow(row.Employee, row.User, readOnly: true)
            {
                Owner = Window.GetWindow(this)
            };
            dialog.ShowDialog();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (GetRow(sender) is not { } row)
                return;
            var dialog = new EmployeeEditorWindow(row.Employee, row.User)
            {
                Owner = Window.GetWindow(this)
            };
            if (dialog.ShowDialog() != true)
                return;

            try
            {
                int excludedUserId = row.User?.UserId ?? 0;
                if (_context.Users.Any(user =>
                    user.Username == dialog.Username && user.UserId != excludedUserId))
                    throw new InvalidOperationException("This username already exists.");

                using var transaction = _context.Database.BeginTransaction();
                var employee = _context.Employees.Find(row.Employee.EmployeeId);
                var user = row.User is null ? null : _context.Users.Find(row.User.UserId);
                if (employee is null)
                    throw new InvalidOperationException("Employee no longer exists.");

                if (user is null)
                {
                    user = new User
                    {
                        Username = dialog.Username,
                        PasswordHash = PasswordHasher.HashPassword(
                            string.IsNullOrEmpty(dialog.Password) ? "12345678" : dialog.Password),
                        Role = dialog.AccountRole,
                        IsActive = dialog.IsActive
                    };
                    _context.Users.Add(user);
                    _context.SaveChanges();
                    employee.UserId = user.UserId;
                }
                else
                {
                    user.Username = dialog.Username;
                    user.Role = dialog.AccountRole;
                    user.IsActive = dialog.IsActive;
                    if (!string.IsNullOrEmpty(dialog.Password))
                        user.PasswordHash = PasswordHasher.HashPassword(dialog.Password);
                }

                employee.FullName = dialog.FullName;
                employee.Phone = dialog.Phone;
                employee.Address = dialog.Address;
                employee.Position = dialog.Position;
                employee.HireDate = dialog.HireDate;
                employee.IsActive = dialog.IsActive;
                _context.SaveChanges();
                transaction.Commit();
                LoadEmployees();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to update employee: {ex.Message}", "Employee Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (GetRow(sender) is not { } row)
                return;
            if (MessageBox.Show($"Delete employee '{row.FullName}' and their login account?",
                    "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;

            try
            {
                using var transaction = _context.Database.BeginTransaction();
                var employee = _context.Employees.Find(row.Employee.EmployeeId);
                if (employee is not null)
                {
                    var linkedUser = employee.UserId.HasValue
                        ? _context.Users.Find(employee.UserId.Value)
                        : row.User is null ? null : _context.Users.Find(row.User.UserId);
                    _context.Employees.Remove(employee);
                    _context.SaveChanges();
                    if (linkedUser is not null)
                    {
                        _context.Users.Remove(linkedUser);
                        _context.SaveChanges();
                    }
                }
                transaction.Commit();
                LoadEmployees();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to delete employee: {ex.Message}", "Employee Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EmployeesGrid_MouseDoubleClick(object sender, RoutedEventArgs e)
        {
            if (EmployeesGrid.SelectedItem is EmployeeRow row)
            {
                var dialog = new EmployeeEditorWindow(row.Employee, row.User, context: _context)
                {
                    Owner = Window.GetWindow(this)
                };
                if (dialog.ShowDialog() == true)
                    LoadEmployees();
            }
        }

        private static EmployeeRow? GetRow(object sender) =>
            (sender as FrameworkElement)?.DataContext as EmployeeRow;

        private sealed class EmployeeRow
        {
            public Employee Employee { get; init; } = null!;
            public User? User { get; init; }
            public string Username { get; init; } = string.Empty;
            public string Role { get; init; } = string.Empty;
            public string FullName { get; init; } = string.Empty;
            public string Phone { get; init; } = string.Empty;
            public string? Position { get; init; }
            public bool IsActive { get; init; }
        }
    }
}
