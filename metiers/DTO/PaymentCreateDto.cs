using System.ComponentModel.DataAnnotations;

namespace metiers.DTO
{
    public class PaymentCreateDto
    {
        [Required]
        public decimal Amount { get; set; }

        [Required]
        [MaxLength(50)]
        public string PaymentMethod { get; set; } = "CreditCard";

        [MaxLength(200)]
        public string? TransactionId { get; set; }

        [MaxLength(500)]
        public string? PaymentDetails { get; set; }
    }
}

