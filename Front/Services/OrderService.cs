using metiers.DTO;
using System.Net.Http.Json;

namespace Front.Services
{
    public class OrderService
    {
        private readonly HttpClient _http;
        public OrderService(HttpClient http) => _http = http;

        public async Task<List<OrderDto>> GetOrders(string userId)
        {
            try
            {
                var result = await _http.GetFromJsonAsync<List<OrderDto>>($"/api/Order/user/{userId}");
                return result ?? new List<OrderDto>();
            }
            catch
            {
                return new List<OrderDto>();
            }
        }

        public async Task<List<OrderDto>> GetAllOrders()
        {
            try
            {
                var result = await _http.GetFromJsonAsync<List<OrderDto>>("/api/Order");
                return result ?? new List<OrderDto>();
            }
            catch
            {
                return new List<OrderDto>();
            }
        }

        public async Task<OrderDto?> GetOrder(int id)
        {
            try
            {
                return await _http.GetFromJsonAsync<OrderDto>($"/api/Order/{id}");
            }
            catch
            {
                return null;
            }
        }

        public async Task<OrderDto?> CreateOrder(OrderCreateDto dto)
        {
            try
            {
                var res = await _http.PostAsJsonAsync("/api/Order", dto);
                
                if (!res.IsSuccessStatusCode)
                {
                    var errorContent = await res.Content.ReadAsStringAsync();
                    throw new HttpRequestException($"Order creation failed: {res.StatusCode} - {errorContent}");
                }
                
                return await res.Content.ReadFromJsonAsync<OrderDto>();
            }
            catch (HttpRequestException)
            {
                throw; // Re-throw HTTP exceptions so they can be caught and displayed
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to create order: {ex.Message}", ex);
            }
        }

        public async Task<bool> DeleteOrder(int id)
        {
            try
            {
                var res = await _http.DeleteAsync($"/api/Order/{id}");
                return res.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
    }
}
