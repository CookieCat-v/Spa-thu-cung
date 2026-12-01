using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLy.Models
{
    public class Pet
    {
        private string _petName = "";
        private string _ownerName = "";
        private string _petId = "";
        private string _petNote = "";
        private string _phone = "";
        private string _customerCCCD = "";

        [Key]
        public string PetId { get => _petId; set => _petId = value; }

        public string PetName { get => _petName; set => _petName = value; }
        public string OwnerName { get => _ownerName; set => _ownerName = value; }
        public string PetNote { get => _petNote; set => _petNote = value; }
        public string Phone { get => _phone; set => _phone = value; }

        public string CustomerCCCD { get => _customerCCCD; set => _customerCCCD = value; }

        [ForeignKey("CustomerCCCD")]
        public Customer? Customer { get; set; }
    }
}