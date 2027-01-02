using System.ComponentModel.DataAnnotations;

namespace QuanLy.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }

        public int? UserId { get; set; }

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [MaxLength(15)]
        public string Phone { get; set; } = string.Empty;

        public string? Email { get; set; }

        public string? Address { get; set;}

        public string? Position { get; set; }

        public DateTime? HireDate { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation Properties
        public ICollection<AppointmentDetail> AppointmentDetails { get; set; }
            = new List<AppointmentDetail>();
    }
}