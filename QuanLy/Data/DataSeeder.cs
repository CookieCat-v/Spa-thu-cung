using Microsoft.EntityFrameworkCore;
using QuanLy.Models;
using QuanLy.Services;

namespace QuanLy.Data
{
    public static class DataSeeder
    {
        public static async Task SeedEmployeeAsync(AppDbContext context)
        {
            await EnsureUserAsync(context,
                "clerk01", "12345678", UserRole.Employee,
                "Clerk Employee", "0900000001");

            await EnsureUserAsync(context,
                "admin01", "12345678", UserRole.Manager,
                "System Administrator", "0900000000");
        }

        private static async Task EnsureUserAsync(
            AppDbContext context,
            string username,
            string password,
            UserRole role,
            string fullName,
            string phone)
        {
            var user = await context.Users
                .FirstOrDefaultAsync(u => u.Username == username);

            if (user is null)
            {
                user = new User
                {
                    Username = username,
                    PasswordHash = PasswordHasher.HashPassword(password),
                    Role = role,
                    IsActive = true
                };
                context.Users.Add(user);
                await context.SaveChangesAsync();
            }

            if (role == UserRole.Manager)
                return;

            bool employeeExists = await context.Employees
                .AnyAsync(employee => employee.UserId == user.UserId);

            if (!employeeExists)
            {
                context.Employees.Add(new Employee
                {
                    UserId = user.UserId,
                    FullName = fullName,
                    Phone = phone,
                    Position = "Clerk",
                    HireDate = DateTime.Now.Date,
                    IsActive = true
                });
                await context.SaveChangesAsync();
            }
        }
    }
}