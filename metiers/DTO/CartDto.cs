namespace metiers.DTO
{
    public class CartDto
    {
        public int CartId { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<CartItemDto> Items { get; set; } = new();
        public decimal Total { get; set; }
    }

}
