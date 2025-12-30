using Front.Models;
using metiers.DTO;
using System.Net.Http.Json;

namespace Front.Services
{
    public class AccountService
    {
        private readonly HttpClient _http;
        public AccountService(HttpClient http) => _http = http;

        // Login: returns LoginResponse with token
        public async Task<LoginResponse?> Login(LoginDTO dto)
        {
            try
            {
                var res = await _http.PostAsJsonAsync("/api/Account/Login", dto);
                
                if (res.IsSuccessStatusCode)
                {
                    return await res.Content.ReadFromJsonAsync<LoginResponse>();
                }
                
                return null;
            }
            catch (HttpRequestException)
            {
                return null;
            }
        }

        // Register new user - returns tuple with success status and error message
        public async Task<(bool Success, string? ErrorMessage)> Register(NewUserDTO dto)
        {
            try
            {
                var res = await _http.PostAsJsonAsync("/api/Account/Register", dto);
                
                if (res.IsSuccessStatusCode)
                {
                    return (true, null);
                }
                
                // Try to read error message from response
                string? errorMessage = null;
                try
                {
                    var errorContent = await res.Content.ReadAsStringAsync();
                    if (!string.IsNullOrEmpty(errorContent))
                    {
                        // Try to parse as JSON first (for structured errors)
                        try
                        {
                            using var doc = System.Text.Json.JsonDocument.Parse(errorContent);
                            if (doc.RootElement.TryGetProperty("message", out var messageProp))
                            {
                                errorMessage = messageProp.GetString();
                            }
                            else if (doc.RootElement.TryGetProperty("errors", out var errorsProp))
                            {
                                // Handle ModelState errors
                                var errors = new List<string>();
                                foreach (var error in errorsProp.EnumerateObject())
                                {
                                    foreach (var err in error.Value.EnumerateArray())
                                    {
                                        errors.Add(err.GetString() ?? "");
                                    }
                                }
                                errorMessage = string.Join("; ", errors);
                            }
                            else if (doc.RootElement.ValueKind == System.Text.Json.JsonValueKind.String)
                            {
                                errorMessage = doc.RootElement.GetString();
                            }
                        }
                        catch
                        {
                            // If not JSON, use as plain text
                            errorMessage = errorContent.Trim('"');
                        }
                    }
                }
                catch { }
                
                // Default error messages based on status code
                if (string.IsNullOrEmpty(errorMessage))
                {
                    errorMessage = res.StatusCode == System.Net.HttpStatusCode.BadRequest 
                        ? "Invalid registration data. Please check your information."
                        : res.StatusCode == System.Net.HttpStatusCode.Conflict
                        ? "User already exists with this username or email."
                        : "Registration failed. Please try again.";
                }
                
                return (false, errorMessage);
            }
            catch (HttpRequestException ex)
            {
                return (false, "Unable to connect to the server. Please check your connection.");
            }
            catch (Exception ex)
            {
                return (false, "An unexpected error occurred. Please try again.");
            }
        }

        // Get a single user by ID
        public async Task<UserDto?> GetUserById(string id)
        {
            try
            {
                return await _http.GetFromJsonAsync<UserDto>($"/api/Account/users/{id}");
            }
            catch
            {
                return null;
            }
        }

        // Update current user profile
        public async Task<bool> UpdateUserProfile(string id, UserDto dto)
        {
            try
            {
                var res = await _http.PutAsJsonAsync($"/api/Account/profile/{id}", dto);
                return res.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        // Get list of users (admin functionality)
        public async Task<List<UserDto>> GetUsers()
        {
            try
            {
                var result = await _http.GetFromJsonAsync<List<UserDto>>("/api/Account/users");
                return result ?? new List<UserDto>();
            }
            catch
            {
                return new List<UserDto>();
            }
        }

        // Delete a user (admin functionality)
        public async Task<bool> DeleteUser(string id)
        {
            try
            {
                var res = await _http.DeleteAsync($"/api/Account/users/{id}");
                return res.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        // Update a user (admin functionality)
        public async Task<bool> UpdateUser(string id, UserDto dto)
        {
            try
            {
                var res = await _http.PutAsJsonAsync($"/api/Account/users/{id}", dto);
                return res.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        // Change password
        public async Task<(bool Success, string? ErrorMessage)> ChangePassword(string id, ChangePasswordDTO dto)
        {
            try
            {
                var res = await _http.PostAsJsonAsync($"/api/Account/change-password/{id}", dto);
                if (res.IsSuccessStatusCode)
                {
                    return (true, null);
                }
                
                var errorContent = await res.Content.ReadAsStringAsync();
                return (false, errorContent.Trim('"'));
            }
            catch
            {
                return (false, "An error occurred while changing password. Please try again.");
            }
        }

        // Change email
        public async Task<(bool Success, string? ErrorMessage)> ChangeEmail(string id, ChangeEmailDTO dto)
        {
            try
            {
                var res = await _http.PostAsJsonAsync($"/api/Account/change-email/{id}", dto);
                if (res.IsSuccessStatusCode)
                {
                    return (true, null);
                }
                
                var errorContent = await res.Content.ReadAsStringAsync();
                return (false, errorContent.Trim('"'));
            }
            catch
            {
                return (false, "An error occurred while changing email. Please try again.");
            }
        }

        // Change username
        public async Task<(bool Success, string? ErrorMessage, string? NewUsername)> ChangeUsername(string id, ChangeUsernameDTO dto)
        {
            try
            {
                var res = await _http.PostAsJsonAsync($"/api/Account/change-username/{id}", dto);
                if (res.IsSuccessStatusCode)
                {
                    var response = await res.Content.ReadFromJsonAsync<ChangeUsernameResponse>();
                    return (true, null, response?.Username);
                }
                
                var errorContent = await res.Content.ReadAsStringAsync();
                return (false, errorContent.Trim('"'), null);
            }
            catch
            {
                return (false, "An error occurred while changing username. Please try again.", null);
            }
        }
    }

    public class ChangeUsernameResponse
    {
        public string? Username { get; set; }
    }
}
