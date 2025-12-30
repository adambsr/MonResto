namespace Front.Services
{
    public static class ImageHelper
    {
        private const string ApiBaseUrl = "http://localhost:5281";

        public static string GetImageUrl(string? imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl))
                return string.Empty;

            // If it's already a full URL (starts with http:// or https://), return as is
            if (imageUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || 
                imageUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                return imageUrl;
            }

            // If it's a relative path starting with /, prepend API base URL
            if (imageUrl.StartsWith("/"))
            {
                return $"{ApiBaseUrl}{imageUrl}";
            }

            // Otherwise, assume it's a relative path and prepend API base URL with /
            return $"{ApiBaseUrl}/{imageUrl}";
        }
    }
}

