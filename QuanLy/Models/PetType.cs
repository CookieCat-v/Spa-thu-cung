using System.ComponentModel.DataAnnotations;

namespace QuanLy.Models
{
    public class PetType
    {
        [Key]
        public int PetTypeId { get; set; }

        [Required]
        [MaxLength(50)]
        public string TypeName { get; set; } = string.Empty;

        public string? Description { get; set; }

        // Navigation Properties
        public ICollection<Pet> Pets { get; set; }
            = new List<Pet>();
    }
}