using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PMS.Models
{
    public class Supplier
    {
        [Key]
        public int SupplierId { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;
        public string? ContactPerson { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? PaymentTerms { get; set; }

        [Column(TypeName = "decimal(3,2)")]
        public decimal? Rating { get; set; }
        public string? DeliveryTime { get; set; }

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
