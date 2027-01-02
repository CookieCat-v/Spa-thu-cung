using System.ComponentModel.DataAnnotations;

namespace QuanLy.Models
{
    public class ServiceCategory
    {
        [Key]
        public int CategoryId { get; set; }

        [Required]
        [MaxLength(100)]
        public string CategoryName { get; set; } = string.Empty;

        public string? Description { get; set; }

        // Navigation Properties
        public ICollection<Service> Services { get; set; }
            = new List<Service>();
    }
}