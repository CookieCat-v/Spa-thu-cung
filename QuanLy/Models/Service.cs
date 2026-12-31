using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLy.Models
{
    public class Service
    {
        [Key]
        public int ServiceId { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [Required]
        [MaxLength(100)]
        public string ServiceName { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public int Duration { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation Properties
        public ServiceCategory Category { get; set; } = null!;

        public ICollection<AppointmentDetail> AppointmentDetails { get; set; }
            = new List<AppointmentDetail>();
    }
}