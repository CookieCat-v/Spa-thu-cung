using System.ComponentModel.DataAnnotations;

namespace QuanLy.Models
{
    public class Appointment
    {
        [Key]
        public int AppointmentId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        public int? PetId { get; set; }

        [MaxLength(100)]
        public string? PetNameSnapshot { get; set; }

        [MaxLength(50)]
        public string? PetTypeSnapshot { get; set; }

        [MaxLength(100)]
        public string? PetBreedSnapshot { get; set; }

        public bool NeedsReview { get; set; }

        [MaxLength(500)]
        public string? ClerkMessage { get; set; }

        [Required, MaxLength(100)]
        public string CustomerName { get; set; } = string.Empty;

        [Required, MaxLength(15)]
        public string Phone { get; set; } = string.Empty;

        public string? Email { get; set; }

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