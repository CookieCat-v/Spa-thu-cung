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
        public DateTime? ProposedAppointmentDate { get; set; }

        [Required]
        public string Status { get; set; } = "Pending";
        [NotMapped]
        public bool CanBeCancelled => Status is not "Cancelled" and not "Completed";

        [NotMapped]
        public bool CanConfirmReschedule => Status == "Reschedule Pending" && ProposedAppointmentDate.HasValue;

        [NotMapped]
        public DateTime DisplaySchedule => ProposedAppointmentDate ?? AppointmentDate;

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
        [NotMapped]
        public string ServiceSummary => string.Join(", ",
            Details.Select(detail => detail.Service?.ServiceName).Where(name => !string.IsNullOrWhiteSpace(name)));

        [NotMapped]
        public string AssignedGroomers => string.Join(", ", Details
            .Select(detail => detail.Employee?.FullName)
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Distinct());

        public ICollection<AppointmentDetail> Details { get; set; }
            = new List<AppointmentDetail>();
        public string? RequestedPetType { get; set; }
    }
}