using metiers.DTO;
using System.Net.Http.Json;

namespace Front.Services
{
    public class CartService
    {
        private readonly HttpClient _http;
        public CartService(HttpClient http) => _http = http;

        // Event to notify when cart changes
        public event Action? OnChange;
        private void NotifyStateChanged() => OnChange?.Invoke();

        // Get the cart for a user
        public async Task<CartDto?> GetCart(string userId)
        {
            try
            {
                return await _http.GetFromJsonAsync<CartDto>($"/api/Cart/{userId}");
            }
            catch
            {
                return null;
            }
        }

        // Add item to user's cart
        public async Task<CartDto?> AddItem(string userId, CartItemCreateDto item)
        {
            try
            {
                var res = await _http.PostAsJsonAsync($"/api/Cart/{userId}/items", item);
                res.EnsureSuccessStatusCode();
                var cart = await res.Content.ReadFromJsonAsync<CartDto>();
                NotifyStateChanged();
                return cart;
            }
            catch
            {
                return null;
            }
        }

        // Update item quantity in cart
        public async Task<CartDto?> UpdateItemQuantity(string userId, int itemId, int quantity)
        {
            try
            {
                var dto = new CartItemCreateDto
                {
                    ArticleId = 0, // Not used for update, but required by DTO
                    Quantity = quantity
                };
                var res = await _http.PutAsJsonAsync($"/api/Cart/{userId}/items/{itemId}", dto);
                if (res.IsSuccessStatusCode)
                {
                    var cart = await res.Content.ReadFromJsonAsync<CartDto>();
                    NotifyStateChanged();
                    return cart;
                }
                return null;
            }
            catch
            {
                return null;
            }
        }

        // Remove item from cart
        public async Task<bool> RemoveItem(string userId, int itemId)
        {
            try
            {
                var res = await _http.DeleteAsync($"/api/Cart/{userId}/items/{itemId}");
                if (res.IsSuccessStatusCode)
                {
                    NotifyStateChanged();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        // Clear all items from cart
        public async Task<bool> ClearCart(string userId)
        {
            try
            {
                var res = await _http.DeleteAsync($"/api/Cart/{userId}");
                if (res.IsSuccessStatusCode)
                {
                    NotifyStateChanged();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        // Get total number of items in cart
        public async Task<int> GetCartCountAsync(string userId)
        {
            try
            {
                var cart = await GetCart(userId);
                if (cart?.Items == null) return 0;
                return cart.Items.Sum(i => i.Quantity);
            }
            catch
            {
                return 0;
            }
        }
    }
}
