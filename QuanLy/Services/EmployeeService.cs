using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using QuanLy.Data;
using QuanLy.Models;

namespace QuanLy.Services
{
    public class EmployeeListItem
    {
        public int EmployeeId { get; set; }
        public int? UserId { get; set; }
        public string? Username { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string Position { get; set; } = string.Empty;
        public DateTime? HireDate { get; set; }
        public bool IsActive { get; set; }
        public int ActivePetCount { get; set; }

        public bool IsGroomer =>
            string.Equals(Position, EmployeeService.PositionGroomer, StringComparison.OrdinalIgnoreCase);

        public string StatusText => IsActive ? "Đang hoạt động" : "Ngừng hoạt động";
        public string ActivePetCountDisplay => IsGroomer ? ActivePetCount.ToString() : "-";
        public string HireDateDisplay => HireDate?.ToString("dd/MM/yyyy") ?? string.Empty;
    }

    public record PendingAppointmentInfo(
        int AppointmentId,
        string CustomerName,
        DateTime AppointmentDate,
        string Status);

    public class EmployeeSaveRequest
    {
        public int? EmployeeId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string Position { get; set; } = EmployeeService.PositionGroomer;
        public DateTime? HireDate { get; set; }
        public string? Username { get; set; }
        public string? Password { get; set; }
    }

    public class EmployeeService
    {
        public const string PositionGroomer = "Groomer";
        public const string PositionReceptionist = "Lễ tân";
        public const string PositionManager = "Quản lý";

        public static readonly string[] Positions =
        {
            PositionGroomer,
            PositionReceptionist,
            PositionManager
        };

        private static readonly string[] UnfinishedStatuses = { "Pending", "Confirmed" };

        private readonly AppDbContext _context;

        public EmployeeService(AppDbContext context)
        {
            _context = context;
        }

        public static bool RequiresAccount(string? position) =>
            position == PositionReceptionist || position == PositionManager;

        public static UserRole GetUserRole(string position) =>
            position == PositionManager ? UserRole.Manager : UserRole.Employee;

        public List<EmployeeListItem> GetEmployees()
        {
            var employees = _context.Employees
                .AsNoTracking()
                .OrderByDescending(e => e.IsActive)
                .ThenBy(e => e.FullName)
                .ToList();

            var userIds = employees
                .Where(e => e.UserId.HasValue)
                .Select(e => e.UserId!.Value)
                .Distinct()
                .ToList();

            var usernames = _context.Users
                .AsNoTracking()
                .Where(u => userIds.Contains(u.UserId))
                .ToDictionary(u => u.UserId, u => u.Username);

            var busy = _context.AppointmentDetails
                .AsNoTracking()
                .Where(d => d.EmployeeId != null &&
                            UnfinishedStatuses.Contains(d.Appointment.Status))
                .Select(d => new { d.EmployeeId, d.AppointmentId, d.Appointment.PetId })
                .ToList();

            return employees.Select(e =>
            {
                string? username = e.UserId.HasValue && usernames.TryGetValue(e.UserId.Value, out var u)
                    ? u
                    : null;

                int petCount = 0;
                if (string.Equals(e.Position, PositionGroomer, StringComparison.OrdinalIgnoreCase))
                {
                    petCount = busy
                        .Where(b => b.EmployeeId == e.EmployeeId)
                        .Select(b => b.PetId ?? -b.AppointmentId)
                        .Distinct()
                        .Count();
                }

                return new EmployeeListItem
                {
                    EmployeeId = e.EmployeeId,
                    UserId = e.UserId,
                    Username = username,
                    FullName = e.FullName,
                    Phone = e.Phone,
                    Address = e.Address,
                    Position = e.Position ?? string.Empty,
                    HireDate = e.HireDate,
                    IsActive = e.IsActive,
                    ActivePetCount = petCount
                };
            }).ToList();
        }

        public List<PendingAppointmentInfo> GetUnfinishedAppointments(int employeeId)
        {
            return _context.AppointmentDetails
                .AsNoTracking()
                .Where(d => d.EmployeeId == employeeId &&
                            UnfinishedStatuses.Contains(d.Appointment.Status))
                .Select(d => new
                {
                    d.Appointment.AppointmentId,
                    d.Appointment.CustomerName,
                    d.Appointment.AppointmentDate,
                    d.Appointment.Status
                })
                .Distinct()
                .OrderBy(a => a.AppointmentDate)
                .ThenBy(a => a.AppointmentId)
                .ToList()
                .Select(a => new PendingAppointmentInfo(
                    a.AppointmentId,
                    a.CustomerName,
                    a.AppointmentDate,
                    a.Status))
                .ToList();
        }

        public (bool Success, string Message) SaveEmployee(EmployeeSaveRequest request)
        {
            string fullName = request.FullName?.Trim() ?? string.Empty;
            string phone = request.Phone?.Trim() ?? string.Empty;
            string? address = string.IsNullOrWhiteSpace(request.Address) ? null : request.Address.Trim();
            string position = request.Position?.Trim() ?? string.Empty;
            string username = request.Username?.Trim() ?? string.Empty;
            string password = request.Password ?? string.Empty;

            if (string.IsNullOrWhiteSpace(fullName))
                return (false, "Vui lòng nhập họ tên nhân viên.");

            if (string.IsNullOrWhiteSpace(phone))
                return (false, "Vui lòng nhập số điện thoại.");

            if (!Regex.IsMatch(phone, @"^[0-9]{9,15}$"))
                return (false, "Số điện thoại không hợp lệ (chỉ gồm 9-15 chữ số).");

            if (!Positions.Contains(position))
                return (false, "Vui lòng chọn vị trí hợp lệ.");

            bool phoneExists = _context.Employees
                .AsNoTracking()
                .Any(e => e.Phone == phone && e.EmployeeId != (request.EmployeeId ?? 0));

            if (phoneExists)
                return (false, "Số điện thoại đã tồn tại trong danh sách nhân viên.");

            bool isEdit = request.EmployeeId.HasValue;
            Employee? existingEmployee = null;
            if (isEdit)
            {
                existingEmployee = _context.Employees.FirstOrDefault(e => e.EmployeeId == request.EmployeeId!.Value);
                if (existingEmployee == null)
                    return (false, "Nhân viên không còn tồn tại.");
            }

            bool needsAccount = RequiresAccount(position);
            int? existingUserId = existingEmployee?.UserId;

            if (needsAccount)
            {
                if (string.IsNullOrWhiteSpace(username))
                    return (false, "Vui lòng nhập tên đăng nhập cho vị trí này.");

                if (username.Length < 4)
                    return (false, "Tên đăng nhập phải có ít nhất 4 ký tự.");

                bool isNewAccount = !existingUserId.HasValue;
                if (isNewAccount && string.IsNullOrEmpty(password))
                    return (false, "Vui lòng nhập mật khẩu cho tài khoản mới.");

                if (!string.IsNullOrEmpty(password) && password.Length < 6)
                    return (false, "Mật khẩu phải có ít nhất 6 ký tự.");

                string lowerUsername = username.ToLower();
                bool usernameExists = _context.Users
                    .AsNoTracking()
                    .Any(u => u.Username.ToLower() == lowerUsername && u.UserId != (existingUserId ?? 0));

                if (usernameExists)
                    return (false, "Tên đăng nhập đã tồn tại.");
            }

            using var transaction = _context.Database.BeginTransaction();
            try
            {
                if (!isEdit)
                {
                    int? newUserId = null;
                    if (needsAccount)
                    {
                        var user = new User
                        {
                            Username = username,
                            PasswordHash = PasswordHasher.HashPassword(password),
                            Role = GetUserRole(position),
                            IsActive = true
                        };
                        _context.Users.Add(user);
                        _context.SaveChanges();
                        newUserId = user.UserId;
                    }

                    var employee = new Employee
                    {
                        UserId = newUserId,
                        FullName = fullName,
                        Phone = phone,
                        Address = address,
                        Position = position,
                        HireDate = request.HireDate?.Date,
                        IsActive = true
                    };
                    _context.Employees.Add(employee);
                    _context.SaveChanges();
                }
                else
                {
                    existingEmployee!.FullName = fullName;
                    existingEmployee.Phone = phone;
                    existingEmployee.Address = address;
                    existingEmployee.Position = position;
                    existingEmployee.HireDate = request.HireDate?.Date;

                    if (needsAccount)
                    {
                        if (!existingEmployee.UserId.HasValue)
                        {
                            var user = new User
                            {
                                Username = username,
                                PasswordHash = PasswordHasher.HashPassword(password),
                                Role = GetUserRole(position),
                                IsActive = existingEmployee.IsActive
                            };
                            _context.Users.Add(user);
                            _context.SaveChanges();
                            existingEmployee.UserId = user.UserId;
                        }
                        else
                        {
                            var user = _context.Users.FirstOrDefault(u => u.UserId == existingEmployee.UserId.Value);
                            if (user == null)
                                return (false, "Không tìm thấy tài khoản đăng nhập liên kết.");

                            user.Username = username;
                            user.Role = GetUserRole(position);
                            user.IsActive = existingEmployee.IsActive;
                            if (!string.IsNullOrEmpty(password))
                                user.PasswordHash = PasswordHasher.HashPassword(password);
                        }
                    }
                    else if (existingEmployee.UserId.HasValue)
                    {
                        var user = _context.Users.FirstOrDefault(u => u.UserId == existingEmployee.UserId.Value);
                        if (user != null)
                            user.IsActive = false;
                    }

                    _context.SaveChanges();
                }

                transaction.Commit();
                return (true, isEdit ? "Đã cập nhật thông tin nhân viên." : "Đã thêm nhân viên mới.");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                _context.ChangeTracker.Clear();
                return (false, $"Lưu thất bại: {ex.Message}");
            }
        }

        public (bool Success, string Message) SetActiveStatus(
            int employeeId,
            bool isActive,
            int currentUserId)
        {
            var employee = _context.Employees.FirstOrDefault(e => e.EmployeeId == employeeId);
            if (employee == null)
                return (false, "Nhân viên không còn tồn tại.");

            if (!isActive && employee.UserId.HasValue && employee.UserId.Value == currentUserId)
                return (false, "Không thể ngừng hoạt động tài khoản đang đăng nhập.");

            employee.IsActive = isActive;

            if (employee.UserId.HasValue)
            {
                var user = _context.Users.FirstOrDefault(u => u.UserId == employee.UserId.Value);
                if (user != null)
                {
                    user.IsActive = isActive && RequiresAccount(employee.Position);
                }
            }

            _context.SaveChanges();
            return (true, isActive
                ? "Đã kích hoạt lại nhân viên."
                : "Đã ngừng hoạt động nhân viên.");
        }
    }
}
