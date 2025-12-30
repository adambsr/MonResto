namespace metiers.DTO
{
    public class PaymentDto
    {
        public int PaymentId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public int? OrderId { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? TransactionId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
    }
}

