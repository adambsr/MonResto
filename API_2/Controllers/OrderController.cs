using metiers.DTO;
using metiers.Models;
using API_2.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace API_2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // All endpoints require authentication
    public class OrderController : ControllerBase
    {
        private readonly IOrderRepository _repo;
        private readonly IArticleRepository _articleRepo;
        private readonly IPaymentRepository _paymentRepo;

        public OrderController(IOrderRepository repo, IArticleRepository articleRepo, IPaymentRepository paymentRepo)
        {
            _repo = repo;
            _articleRepo = articleRepo;
            _paymentRepo = paymentRepo;
        }

        // ---------------------- GET ALL ORDERS (ADMIN) ----------------------
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _repo.GetAllOrdersWithItemsAsync();

            // Map to OrderDto
            var orderDtos = orders.Select(o => new OrderDto
            {
                OrderId = o.Id,
                OrderDate = o.CreatedAt,
                TotalPrice = o.TotalAmount,
                Items = o.Items?.Select(i => new OrderItemDto
                {
                    ArticleId = i.ArticleId,
                    ArticleName = i.Article?.Name,
                    UnitPrice = i.UnitPrice,
                    Quantity = i.Quantity
                }).ToList() ?? new List<OrderItemDto>()
            });

            return Ok(orderDtos);
        }

        // ---------------------- GET ORDERS BY USER ----------------------
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetOrdersByUser(string userId)
        {
            // Users can only see their own orders unless Admin
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (currentUserId != userId && !User.IsInRole("Admin"))
                return Forbid();

            var orders = await _repo.GetOrdersByUser(userId);
            if (orders == null || !orders.Any()) return Ok(new List<OrderDto>());

            // Map to OrderDto
            var orderDtos = orders.Select(o => new OrderDto
            {
                OrderId = o.Id,
                OrderDate = o.CreatedAt,
                TotalPrice = o.TotalAmount,
                Items = o.Items?.Select(i => new OrderItemDto
                {
                    ArticleId = i.ArticleId,
                    UnitPrice = i.UnitPrice,
                    Quantity = i.Quantity
                }).ToList() ?? new List<OrderItemDto>()
            });

            return Ok(orderDtos);
        }

        // ---------------------- CREATE ORDER ----------------------
        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] OrderCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Get current user ID
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(currentUserId))
                return Unauthorized();

            // Verify payment exists and is completed
            if (!dto.PaymentId.HasValue)
                return BadRequest("Payment ID is required.");

            var payment = await _paymentRepo.GetByIdAsync(dto.PaymentId.Value);
            if (payment == null)
                return BadRequest("Payment not found.");

            if (payment.UserId != currentUserId)
                return Forbid("Payment does not belong to current user.");

            if (payment.Status != "Completed")
                return BadRequest("Payment must be completed before creating order.");

            if (payment.OrderId != null)
                return BadRequest("Payment has already been used for an order.");

            // Fetch articles to get prices
            var articleIds = dto.Items.Select(i => i.ArticleId).ToList();
            var articles = await _articleRepo.GetArticlesByIdsAsync(articleIds);

            if (articles.Count() != articleIds.Count)
                return BadRequest("One or more articles not found.");

            // Calculate total amount
            var totalAmount = dto.Items.Sum(item =>
            {
                var article = articles.First(a => a.Id == item.ArticleId);
                return article.Price * item.Quantity;
            });

            // Verify payment amount matches order total (with tolerance for decimal precision)
            var amountDifference = Math.Abs(payment.Amount - totalAmount);
            if (amountDifference > 0.01m) // Allow 1 cent difference for rounding
                return BadRequest($"Payment amount ({payment.Amount}) does not match order total ({totalAmount}). Difference: {amountDifference}");

            // Build Order with proper UnitPrice
            var orderItems = dto.Items.Select(dtoItem =>
            {
                var article = articles.First(a => a.Id == dtoItem.ArticleId);
                return new OrderItem
                {
                    ArticleId = dtoItem.ArticleId,
                    Quantity = dtoItem.Quantity,
                    UnitPrice = article.Price // Set UnitPrice from article
                };
            }).ToList();

            var order = new Order
            {
                UserId = currentUserId,
                CreatedAt = DateTime.Now,
                Status = "Pending",
                PaymentId = dto.PaymentId.Value,
                Items = orderItems,
                TotalAmount = totalAmount
            };

            // Save order
            await _repo.AddAsync(order);
            await _repo.SaveChangesAsync();

            // Update payment with order ID
            payment.OrderId = order.Id;
            _paymentRepo.Update(payment);
            await _paymentRepo.SaveChangesAsync();

            // Return DTO
            var result = new OrderDto
            {
                OrderId = order.Id,
                OrderDate = order.CreatedAt,
                TotalPrice = order.TotalAmount,
                Items = order.Items.Select(i => new OrderItemDto
                {
                    ArticleId = i.ArticleId,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice
                }).ToList()
            };

            return Ok(result);
        }


        // ---------------------- GET ORDER BY ID ----------------------
        [HttpGet("{orderId}")]
        public async Task<IActionResult> GetOrder(int orderId)
        {
            var order = await _repo.GetOrderWithItemsAsync(orderId);
            if (order == null) return NotFound("Order not found.");

            // Users can only see their own orders unless Admin
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (currentUserId != order.UserId && !User.IsInRole("Admin"))
                return Forbid();

            // Map to OrderDto
            var orderDto = new OrderDto
            {
                OrderId = order.Id,
                OrderDate = order.CreatedAt,
                TotalPrice = order.TotalAmount,
                Items = order.Items?.Select(i => new OrderItemDto
                {
                    ArticleId = i.ArticleId,
                    ArticleName = i.Article?.Name,
                    UnitPrice = i.UnitPrice,
                    Quantity = i.Quantity
                }).ToList() ?? new List<OrderItemDto>()
            };

            return Ok(orderDto);
        }

        // ---------------------- DELETE ORDER ----------------------
        [HttpDelete("{orderId}")]
        [Authorize(Roles = "Admin")] // Only Admin can delete orders
        public async Task<IActionResult> DeleteOrder(int orderId)
        {
            var order = await _repo.GetByIdAsync(orderId);
            if (order == null) return NotFound("Order not found.");

            _repo.Delete(order);
            await _repo.SaveChangesAsync();
            return NoContent();
        }
    }
}
