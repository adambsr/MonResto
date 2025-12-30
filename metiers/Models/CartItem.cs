using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace metiers.Models
{
    public class CartItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int Quantity { get; set; }

        // FK to Cart
        public int CartId { get; set; }
        public Cart Cart { get; set; }

        // FK to Article
        public int ArticleId { get; set; }
        public Article Article { get; set; }
    }
}
