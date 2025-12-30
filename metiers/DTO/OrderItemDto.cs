namespace metiers.DTO
{
    public class OrderItemDto
    {
        public int ArticleId { get; set; }
        public string? ArticleName { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
    }

}
