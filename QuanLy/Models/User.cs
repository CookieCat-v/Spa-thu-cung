using System.ComponentModel.DataAnnotations;

namespace QuanLy.Models
{
    public enum UserRole
    {
        Customer,
        Employee,
        Manager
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