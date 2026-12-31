
using Microsoft.EntityFrameworkCore;
using QuanLy.Data;
using QuanLy.Models;

namespace QuanLy.Services
{
    public class AuthenticationService
    {
        private readonly AppDbContext _context;

        public AuthenticationService(AppDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // EMPLOYEE LOGIN
        // ==========================================

        public async Task<User?> Login(
            string username,
            string password)
        {
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                return null;
            }

            username = username.Trim();

            var user = await _context.Users
                .FirstOrDefaultAsync(u =>
                    u.Username == username);

            if (user == null)
                return null;

            if (!user.IsActive)
                return null;

            // Customer không được đăng nhập qua Employee tab
            if (user.Role == UserRole.Customer)
                return null;

            // Verify password
            bool isPasswordValid = PasswordHasher.VerifyPassword(
                password,
                user.PasswordHash
            );

            if (!isPasswordValid)
                return null;

            return user;
        }

        // ==========================================
        // CUSTOMER LOGIN
        // ==========================================

        public async Task<(
            bool Success,
            string Message,
            Customer? Customer
        )> LoginCustomerAsync(
            string username,
            string password)
        {
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                return (
                    false,
                    "Please enter username and password.",
                    null
                );
            }

            username = username.Trim();

            var user = await _context.Users
                .Include(u => u.Customer)
                .FirstOrDefaultAsync(u =>
                    u.Username == username);

            if (user == null)
            {
                return (
                    false,
                    "Username or password is incorrect.",
                    null
                );
            }

            if (!user.IsActive)
            {
                return (
                    false,
                    "Your account has been disabled.",
                    null
                );
            }

            if (user.Role != UserRole.Customer)
            {
                return (
                    false,
                    "This account is not a customer account.",
                    null
                );
            }

            bool isPasswordValid = PasswordHasher.VerifyPassword(
                password,
                user.PasswordHash
            );

            if (!isPasswordValid)
            {
                return (
                    false,
                    "Username or password is incorrect.",
                    null
                );
            }

            if (user.Customer == null)
            {
                return (
                    false,
                    "Customer profile not found.",
                    null
                );
            }

            return (
                true,
                "Login successful!",
                user.Customer
            );
        }
    }
}
