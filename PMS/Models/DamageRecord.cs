using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PMS.Models
{
    public class DamageRecord
    {
        [Key]
        public int DamageRecordId { get; set; }
        public int ProductId { get; set; }
        public Product? Product { get; set; }

        [Required]
        public int Quantity { get; set; }
        public DateTime DamageDate { get; set; } = DateTime.Now;
        public string? Reason { get; set; }
        public int ReportedByUserId { get; set; }
        public User? ReportedBy { get; set; }
        public int? ApprovedByUserId { get; set; }
        public User? ApprovedBy { get; set; }
        public string Status { get; set; } = "Pending";

        [NotMapped]
        public decimal Cost => (Product?.Price ?? 0) * Quantity;
    }
}
