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

            var clerkUser = await EnsureUserAsync(context, "clerk01", "12345678", UserRole.Employee);
            await EnsureEmployeeProfileAsync(context, clerkUser, "Nhân viên lễ tân 01", "0900000001", "Lễ tân");
            var adminUser = await EnsureUserAsync(context, "admin01", "12345678", UserRole.Admin);
            await EnsureEmployeeProfileAsync(context, adminUser, "Admin 01", "0989529921", "Admin");
            var managerUser = await EnsureUserAsync(context, "manager01", "12345678", UserRole.Manager);
            await EnsureEmployeeProfileAsync(context, managerUser, "Quản lý 01", "0900000002", "Quản lý");
        }

        private static async Task<User> EnsureUserAsync(
            AppDbContext context,
            string username,
            string defaultPassword,
            UserRole role)
        {
            var user = await context.Users.FirstOrDefaultAsync(u => u.Username == username);
            if (user != null)
                return user;

            user = new User
            {
                Username = username,
                PasswordHash = PasswordHasher.HashPassword(defaultPassword),
                Role = role,
                IsActive = true
            };
            context.Users.Add(user);
            await context.SaveChangesAsync();
            return user;
        }

        private static async Task EnsureEmployeeProfileAsync(
            AppDbContext context,
            User user,
            string fullName,
            string defaultPhone,
            string position)
        {
            bool exists = await context.Employees.AnyAsync(e => e.UserId == user.UserId);
            if (exists)
                return;

            string phone = defaultPhone;
            if (await context.Employees.AnyAsync(e => e.Phone == phone))
                return;

            context.Employees.Add(new Employee
            {
                UserId = user.UserId,
                FullName = fullName,
                Phone = phone,
                Position = position,
                HireDate = DateTime.Today,
                IsActive = user.IsActive
            });
            await context.SaveChangesAsync();
        }
    }
}