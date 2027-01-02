using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLy.Models
{
    public class AppointmentDetail
    {
        [Key]
        public int AppointmentDetailId { get; set; }

        [Required]
        public int AppointmentId { get; set; }

        [Required]
        public int ServiceId { get; set; }

        public int? EmployeeId { get; set; }

        [Required]
        public int Quantity { get; set; } = 1;

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        public string? Notes { get; set; }

        // Navigation Properties
        public Appointment Appointment { get; set; } = null!;

        public Service Service { get; set; } = null!;

        public Employee? Employee { get; set; }

        [NotMapped]
        public decimal TotalPrice => Quantity * UnitPrice;
    }
}