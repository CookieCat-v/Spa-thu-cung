using System.ComponentModel.DataAnnotations;

namespace QuanLy.Models
{
    public class Customer
    {
        [Key]
        public int CustomerId { get; set; }

        public int? UserId { get; set; }

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [MaxLength(15)]
        public string Phone { get; set; } = string.Empty;

        public string? Email { get; set; }

        public string? Address { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation Properties
        public ICollection<Pet> Pets { get; set; }
            = new List<Pet>();

        public ICollection<Appointment> Appointments { get; set; }
            = new List<Appointment>();
        public User? User { get; set; }
    }
}