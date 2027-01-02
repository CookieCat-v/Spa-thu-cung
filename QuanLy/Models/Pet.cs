using System.ComponentModel.DataAnnotations;

namespace QuanLy.Models
{
    public class Pet
    {
        [Key]
        public int PetId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        public int PetTypeId { get; set; }

        [Required]
        [MaxLength(100)]
        public string PetName { get; set; } = string.Empty;

        public string? Breed { get; set; }

        public string? Gender { get; set; }

        public DateTime? DateOfBirth { get; set; }

        public double? Weight { get; set; }

        public string? Notes { get; set; }

        public string? ImagePath { get; set; }

        public bool IsInShop { get; set; }

        public DateTime? ShopStatusOverrideAt { get; set; }

        // Navigation Properties
        public Customer Customer { get; set; } = null!;

        public PetType PetType { get; set; } = null!;

        public ICollection<Appointment> Appointments { get; set; }
            = new List<Appointment>();
    }
}