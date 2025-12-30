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
    public class CartController : ControllerBase
    {
        private readonly ICartRepository _repo;

        public CartController(ICartRepository repo)
        {
            _repo = repo;
        }

        // ---------------------- GET USER CART ----------------------
        [HttpGet("{userId}")]
        public async Task<IActionResult> GetCartByUser(string userId)
        {
            // Users can only access their own cart, or admins can access any
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (currentUserId != userId && !User.IsInRole("Admin"))
                return Forbid();

            var cart = await _repo.GetUserCart(userId);
            if (cart == null) return NotFound("Cart not found.");

            // Map to CartDto
            var cartDto = new CartDto
            {
                CartId = cart.Id,
                CreatedAt = cart.CreatedAt,
                Items = cart.Items?.Select(i => new CartItemDto
                {
                    CartItemId = i.Id,
                    ArticleId = i.ArticleId,
                    ArticleName = i.Article?.Name ?? "",
                    UnitPrice = i.Article?.Price ?? 0,
                    Quantity = i.Quantity
                }).ToList() ?? new List<CartItemDto>(),
                Total = cart.Items?.Sum(i => (i.Article?.Price ?? 0) * i.Quantity) ?? 0
            };

            return Ok(cartDto);
        }

        // ---------------------- ADD ITEM ----------------------
        [HttpPost("{userId}/items")]
        public async Task<IActionResult> AddItemToCart(string userId, [FromBody] CartItemCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Users can only modify their own cart unless Admin
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (currentUserId != userId && !User.IsInRole("Admin"))
                return Forbid();

            // Fetch cart
            var cart = await _repo.GetUserCart(userId);

            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = userId,
                    Items = new List<CartItem>(),
                    CreatedAt = DateTime.Now
                };

                await _repo.AddAsync(cart);
            }

            // MAP DTO → ENTITY
            var newItem = new CartItem
            {
                ArticleId = dto.ArticleId,
                Quantity = dto.Quantity,
                CartId = cart.Id
            };

            cart.Items ??= new List<CartItem>();
            cart.Items.Add(newItem);
            await _repo.SaveChangesAsync();

            // Reload cart with article details
            cart = await _repo.GetUserCart(userId);

            // Map to CartDto for response
            var result = new CartDto
            {
                CartId = cart!.Id,
                CreatedAt = cart.CreatedAt,
                Items = cart.Items?.Select(i => new CartItemDto
                {
                    CartItemId = i.Id,
                    ArticleId = i.ArticleId,
                    ArticleName = i.Article?.Name ?? "",
                    UnitPrice = i.Article?.Price ?? 0,
                    Quantity = i.Quantity
                }).ToList() ?? new List<CartItemDto>(),
                Total = cart.Items?.Sum(i => (i.Article?.Price ?? 0) * i.Quantity) ?? 0
            };

            return Ok(result);
        }



        // ---------------------- UPDATE ITEM QUANTITY ----------------------
        [HttpPut("{userId}/items/{itemId}")]
        public async Task<IActionResult> UpdateItemQuantity(string userId, int itemId, [FromBody] CartItemCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Users can only modify their own cart
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (currentUserId != userId && !User.IsInRole("Admin"))
                return Forbid();

            var cart = await _repo.GetUserCart(userId);
            if (cart == null) return NotFound("Cart not found.");

            var item = cart.Items.FirstOrDefault(i => i.Id == itemId);
            if (item == null) return NotFound("Item not found.");

            // Update quantity
            item.Quantity = dto.Quantity;
            await _repo.SaveChangesAsync();

            // Reload cart with article details
            cart = await _repo.GetUserCart(userId);

            // Map to CartDto for response
            var result = new CartDto
            {
                CartId = cart!.Id,
                CreatedAt = cart.CreatedAt,
                Items = cart.Items?.Select(i => new CartItemDto
                {
                    CartItemId = i.Id,
                    ArticleId = i.ArticleId,
                    ArticleName = i.Article?.Name ?? "",
                    UnitPrice = i.Article?.Price ?? 0,
                    Quantity = i.Quantity
                }).ToList() ?? new List<CartItemDto>(),
                Total = cart.Items?.Sum(i => (i.Article?.Price ?? 0) * i.Quantity) ?? 0
            };

            return Ok(result);
        }

        // ---------------------- REMOVE ITEM ----------------------
        [HttpDelete("{userId}/items/{itemId}")]
        public async Task<IActionResult> RemoveItemFromCart(string userId, int itemId)
        {
            // Users can only modify their own cart
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (currentUserId != userId && !User.IsInRole("Admin"))
                return Forbid();

            var cart = await _repo.GetUserCart(userId);
            if (cart == null) return NotFound("Cart not found.");

            var item = cart.Items.FirstOrDefault(i => i.Id == itemId);
            if (item == null) return NotFound("Item not found.");

            cart.Items.Remove(item);
            await _repo.SaveChangesAsync();

            return NoContent();
        }

        // ---------------------- CLEAR CART ----------------------
        [HttpDelete("{userId}")]
        public async Task<IActionResult> ClearCart(string userId)
        {
            // Users can only modify their own cart
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (currentUserId != userId && !User.IsInRole("Admin"))
                return Forbid();

            var cart = await _repo.GetUserCart(userId);
            if (cart == null) return NotFound("Cart not found.");

            cart.Items?.Clear();
            await _repo.SaveChangesAsync();

            return NoContent();
        }
    }
}