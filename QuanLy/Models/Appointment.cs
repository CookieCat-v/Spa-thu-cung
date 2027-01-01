using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace QuanLy.Models
{
    public class Appointment
    {
        [Key]
        public int AppointmentId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        public int? PetId { get; set; }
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

        public Pet? Pet { get; set; }
        public string? RequestedPetName { get; set; }

        [NotMapped]
        public string ServiceNames =>
            string.Join(", ", Details.Select(d => d.Service?.ServiceName));

        [NotMapped]
        public string? DisplayPetName =>
            Pet?.PetName ??
            (string.IsNullOrWhiteSpace(RequestedPetName)
                ? null : $"{RequestedPetName}");

        public ICollection<AppointmentDetail> Details { get; set; }
            = new List<AppointmentDetail>();
        public string? RequestedPetType { get; set; }
    }
}