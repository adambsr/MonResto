using System.ComponentModel.DataAnnotations;

namespace metiers.DTO
{
    public class OrderItemCreateDto
    {
        [Required]
        public int ArticleId { get; set; }

        [Required]
        [Range(1, 99)]
        public int Quantity { get; set; }
    }

}