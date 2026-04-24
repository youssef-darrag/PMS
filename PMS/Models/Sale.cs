using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net.ServerSentEvents;

namespace PMS.Models
{
    public class Sale
    {
        [Key]
        public int SaleId { get; set; }

        [Required]
        public string InvoiceNumber { get; set; } = string.Empty;
        public string? CustomerName { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }
        public string? PaymentMethod { get; set; }
        public DateTime SaleDate { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }

        public ICollection<SaleItem> SaleItems { get; set; } = new List<SaleItem>();
        public DeliveryOrder? DeliveryOrder { get; set; }
    }
}
