using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLy.Models
{
    public class RevenueReport
    {
        [Key]
        public int RevenueReportId { get; set; }

        public DateTime CalculatedAt { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        public ICollection<RevenueReportItem> Items { get; set; } = new List<RevenueReportItem>();
    }

    public class RevenueReportItem
    {
        [Key]
        public int RevenueReportItemId { get; set; }

        public int RevenueReportId { get; set; }

        public int AppointmentIdSnapshot { get; set; }

        public DateTime AppointmentDate { get; set; }

        [Required, MaxLength(100)]
        public string CustomerName { get; set; } = string.Empty;

        [Required, MaxLength(30)]
        public string Status { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public RevenueReport RevenueReport { get; set; } = null!;
    }
}
