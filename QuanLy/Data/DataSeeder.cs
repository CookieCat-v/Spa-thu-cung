using Microsoft.EntityFrameworkCore;
using QuanLy.Models;
using QuanLy.Services;

namespace QuanLy.Data
{
    public static class DataSeeder
    {
        public static async Task SeedEmployeeAsync(
            AppDbContext context)
        {
            if (!await context.Employees.AnyAsync(e => e.Position == "Groomer"))
            {
                context.Employees.AddRange(
                    new Employee { FullName = "Lê Hoàng Nhật Minh", Phone = "0354481184", Position = "Groomer" },
                    new Employee { FullName = "Vũ Nguyễn Sỹ Tường", Phone = "1234567890", Position = "Groomer" });
                await context.SaveChangesAsync();
            }
            if (!await context.PetTypes.AnyAsync())
            {
                context.PetTypes.AddRange(
                    new PetType { TypeName = "Dog" },
                    new PetType { TypeName = "Cat" },
                    new PetType { TypeName = "Other" });
                await context.SaveChangesAsync();
            }

            const string username = "clerk01";

            // Kiểm tra tài khoản đã tồn tại chưa
            bool exists = await context.Users
                .AnyAsync(u => u.Username == username);

            if (exists)
                return;

            var employee = new User
            {
                Username = username,
                PasswordHash = PasswordHasher.HashPassword("12345678"),
                Role = UserRole.Employee,
                IsActive = true
            };

            context.Users.Add(employee);

            await context.SaveChangesAsync();
        }
    }
}