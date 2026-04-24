using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PMS.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;
        public string? Barcode { get; set; }
        public string? ActiveIngredient { get; set; }
        public string? Category { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int MinStock { get; set; } = 10;
        public DateTime ExpirationDate { get; set; }
        public int? SupplierId { get; set; }
        public Supplier? Supplier { get; set; }

        public ICollection<SaleItem> SaleItems { get; set; } = new List<SaleItem>();
        public ICollection<Alert> Alerts { get; set; } = new List<Alert>();
        public ICollection<DamageRecord> Damages { get; set; } = new List<DamageRecord>();
    }
}
