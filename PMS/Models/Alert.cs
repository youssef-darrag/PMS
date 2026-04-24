using System.ComponentModel.DataAnnotations;

namespace PMS.Models
{
    public class Alert
    {
        [Key]
        public int AlertId { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Priority { get; set; } = "Medium";
        public int? ProductId { get; set; }
        public Product? Product { get; set; }
        public DateTime AlertDate { get; set; } = DateTime.Now;
        public bool Resolved { get; set; } = false;
    }
}
