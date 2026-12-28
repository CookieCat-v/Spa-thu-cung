using System.ComponentModel.DataAnnotations;

namespace QuanLy.Models
{
    public class Appointment
    {
        [Key]
        public int AppointmentId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        public int PetId { get; set; }

        [Required]
        public DateTime AppointmentDate { get; set; }

        [Required]
        public string Status { get; set; } = "Pending";

        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation Properties
        public Customer Customer { get; set; } = null!;

        public Pet Pet { get; set; } = null!;

        public ICollection<AppointmentDetail> Details { get; set; }
            = new List<AppointmentDetail>();
    }
}