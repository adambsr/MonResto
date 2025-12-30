using System.ComponentModel.DataAnnotations;

namespace metiers.DTO
{
    public class OrderCreateDto
    {
        [Required]
        public List<OrderItemCreateDto> Items { get; set; }

        [Required]
        public int? PaymentId { get; set; } // Payment must be completed before order creation
    }

}
