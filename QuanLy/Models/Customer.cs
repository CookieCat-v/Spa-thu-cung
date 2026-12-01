using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QuanLy.Models
{
    public class Customer
    {
        [Key]
        [Required]
        [MaxLength(12)]
        public string CCCD { get; set; } = "";

        public string FullName { get; set; } = "";
        public string Phone { get; set; } = "";

        public ICollection<Pet> Pets { get; set; } = new List<Pet>();
    }
}