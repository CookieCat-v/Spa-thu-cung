using System.ComponentModel.DataAnnotations;

namespace QuanLy.Models
{
    public enum UserRole
    {
        Clerk,
        Customer
    }

    public class User
    {
        [Key]
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        public UserRole Role { get; set; }
    }
}