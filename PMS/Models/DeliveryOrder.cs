using System.ComponentModel.DataAnnotations;

namespace PMS.Models
{
    public class DeliveryOrder
    {
        [Key]
        public int DeliveryOrderId { get; set; }
        public int SaleId { get; set; }
        public Sale? Sale { get; set; }

        [Required]
        public string CustomerName { get; set; } = string.Empty;

        [Required]
        public string CustomerPhone { get; set; } = string.Empty;

        [Required]
        public string CustomerAddress { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending";
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public int? DeliveryPersonId { get; set; }
        public User? DeliveryPerson { get; set; }
    }
}
