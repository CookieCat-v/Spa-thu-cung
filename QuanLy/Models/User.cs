using System.ComponentModel.DataAnnotations;

namespace QuanLy.Models
{
    public enum UserRole
    {
        Customer,
        Employee,
        Manager,
        Admin
    }

    public static class UserRoleExtensions
    {
        public static bool CanManageEmployees(this UserRole role) =>
            role is UserRole.Manager or UserRole.Admin;
    }

    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required, MaxLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        public UserRole Role { get; set; } = UserRole.Customer;

        public bool IsActive { get; set; } = true;

        public Customer? Customer { get; set; }
    }
}