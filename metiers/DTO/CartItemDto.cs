namespace metiers.DTO
{
    public class CartItemDto
    {
        public int CartItemId { get; set; }
        public int ArticleId { get; set; }

        public string ArticleName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
    }

}
