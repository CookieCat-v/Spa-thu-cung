using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLy.Models
{
    public class BookingRequest
    {
        public string CustomerName { get; set; } = "";

        public string Phone { get; set; } = "";

        public string? Email { get; set; }

        public string PetName { get; set; } = "";

        public int PetTypeId { get; set; }

        public string? Breed { get; set; }

        public DateTime AppointmentDate { get; set; }

        public string? Notes { get; set; }

        public List<int> ServiceIds { get; set; } = new();
    }
}
