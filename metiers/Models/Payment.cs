using System.ComponentModel.DataAnnotations;

namespace metiers.Models
{
    public class Payment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }

        public int? OrderId { get; set; } // Nullable until order is created

        [Required]
        public decimal Amount { get; set; }

        [Required]
        [MaxLength(50)]
        public string PaymentMethod { get; set; } = "CreditCard"; // CreditCard, DebitCard, PayPal, etc.

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "Pending"; // Pending, Completed, Failed, Refunded

        [MaxLength(200)]
        public string? TransactionId { get; set; } // External payment gateway transaction ID

        [MaxLength(500)]
        public string? PaymentDetails { get; set; } // JSON or encrypted card details

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? CompletedAt { get; set; }

        // Navigation property
        public Order? Order { get; set; }
    }
}

