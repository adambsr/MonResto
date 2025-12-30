using System.ComponentModel.DataAnnotations;

namespace metiers.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Pending";

        [Required]
        public string UserId { get; set; }

        public int? PaymentId { get; set; } // Payment must be completed before order creation (nullable for migration compatibility)

        public List<OrderItem> Items { get; set; } = new();

        // Navigation property
        public Payment? Payment { get; set; }
    }

}
