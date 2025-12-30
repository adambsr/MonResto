using System.ComponentModel.DataAnnotations;

namespace metiers.DTO
{
    public class ArticleUpdateDto
    {
        [StringLength(80)]
        public string Name { get; set; }

        [StringLength(250)]
        public string Description { get; set; }

        public int CategoryId { get; set; }

        [Range(0.1, 10000)]
        public decimal Price { get; set; }

        public string? ImageUrl { get; set; }
    }

}
