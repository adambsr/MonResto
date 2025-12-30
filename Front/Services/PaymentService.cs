using metiers.DTO;
using System.Net.Http.Json;

namespace Front.Services
{
    public class PaymentService
    {
        private readonly HttpClient _http;
        public PaymentService(HttpClient http) => _http = http;

        public async Task<PaymentDto?> CreatePayment(PaymentCreateDto dto)
        {
            try
            {
                var res = await _http.PostAsJsonAsync("/api/Payment", dto);
                res.EnsureSuccessStatusCode();
                return await res.Content.ReadFromJsonAsync<PaymentDto>();
            }
            catch
            {
                return null;
            }
        }

        public async Task<PaymentDto?> CompletePayment(int paymentId, string? transactionId = null)
        {
            try
            {
                var request = new { TransactionId = transactionId };
                var res = await _http.PostAsJsonAsync($"/api/Payment/{paymentId}/complete", request);
                res.EnsureSuccessStatusCode();
                return await res.Content.ReadFromJsonAsync<PaymentDto>();
            }
            catch
            {
                return null;
            }
        }

        public async Task<PaymentDto?> GetPayment(int paymentId)
        {
            try
            {
                return await _http.GetFromJsonAsync<PaymentDto>($"/api/Payment/{paymentId}");
            }
            catch
            {
                return null;
            }
        }

        public async Task<List<PaymentDto>> GetPaymentsByUser(string userId)
        {
            try
            {
                var result = await _http.GetFromJsonAsync<List<PaymentDto>>($"/api/Payment/user/{userId}");
                return result ?? new List<PaymentDto>();
            }
            catch
            {
                return new List<PaymentDto>();
            }
        }

        public async Task<bool> VerifyPayment(int paymentId)
        {
            try
            {
                var res = await _http.GetAsync($"/api/Payment/{paymentId}/verify");
                if (res.IsSuccessStatusCode)
                {
                    var result = await res.Content.ReadFromJsonAsync<dynamic>();
                    return result?.GetProperty("isCompleted").GetBoolean() ?? false;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<PaymentDto>> GetAllPayments()
        {
            try
            {
                var result = await _http.GetFromJsonAsync<List<PaymentDto>>("/api/Payment/all");
                return result ?? new List<PaymentDto>();
            }
            catch
            {
                return new List<PaymentDto>();
            }
        }
    }
}

