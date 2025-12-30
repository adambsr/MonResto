using System.Text.Json.Serialization;

namespace Front.Models
{
    public class LoginResponse
    {
        [JsonPropertyName("token")]
        public string Token { get; set; } = string.Empty;
        
        [JsonPropertyName("expiration")]
        public DateTime Expiration { get; set; }
        
        [JsonPropertyName("username")]
        public string Username { get; set; } = string.Empty;
        
        [JsonPropertyName("roles")]
        public List<string> Roles { get; set; } = new();
    }
}
