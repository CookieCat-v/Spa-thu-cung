using Microsoft.EntityFrameworkCore;
using QuanLy.Data;
using QuanLy.Models;

namespace QuanLy.Services
{
    public class RegistrationService
    {
        private readonly AppDbContext _context;

        public RegistrationService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<(bool Success, string Message)> RegisterCustomerAsync(
            string username,
            string password,
            string fullName,
            string phone,
            string? email)
        {
            // 1. Validate input
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(phone))
            {
                return (false, "Vui lòng nhập đầy đủ thông tin bắt buộc.");
            }

            username = username.Trim();
            fullName = fullName.Trim();
            phone = phone.Trim();
            email = email?.Trim();

            if (password.Length < 8)
                return (false, "Mật khẩu phải có ít nhất 8 ký tự.");

            // 2. Check duplicate username
            bool usernameExists = await _context.Users
                .AnyAsync(u => u.Username == username);

            if (usernameExists)
                return (false, "Tên đăng nhập đã tồn tại.");

            // 3. Check duplicate phone
            bool phoneExists = await _context.Customers
                .AnyAsync(c => c.Phone == phone);

            if (phoneExists)
                return (false, "Số điện thoại đã được sử dụng.");

            // 4. Create User and Customer in one transaction
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var user = new User
                {
                    Username = username,
                    PasswordHash = PasswordHasher.HashPassword(password),
                    Role = UserRole.Customer,
                    IsActive = true
                };

                _context.Users.Add(user);

                // Save first to generate UserId
                await _context.SaveChangesAsync();

                var customer = new Customer
                {
                    UserId = user.UserId,
                    FullName = fullName,
                    Phone = phone,
                    Email = email,
                    CreatedAt = DateTime.Now
                };

                _context.Customers.Add(customer);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return (true, "Đăng ký tài khoản thành công!");
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();

                return (false, "Đã xảy ra lỗi khi đăng ký tài khoản.");
            }
        }
    }
}