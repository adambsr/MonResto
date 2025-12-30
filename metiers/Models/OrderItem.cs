using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace metiers.Models
{
    public class OrderItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Required]
        public decimal UnitPrice { get; set; }

        // FK to Order
        public int OrderId { get; set; }
        public Order Order { get; set; }

        // FK to Article
        public int ArticleId { get; set; }
        public Article Article { get; set; }
    }
}
