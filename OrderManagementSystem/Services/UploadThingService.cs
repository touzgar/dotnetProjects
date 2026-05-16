using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace OrderManagementSystem.Services
{
    public class UploadThingService : IUploadThingService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<UploadThingService> _logger;
        private const string UploadThingApiUrl = "https://api.uploadthing.com/v6";

        public UploadThingService(HttpClient httpClient, IConfiguration configuration, ILogger<UploadThingService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;

            // Use the Secret key for authentication
            var secret = _configuration["UploadThing:Secret"];
            if (!string.IsNullOrEmpty(secret))
            {
                _httpClient.DefaultRequestHeaders.Add("X-Uploadthing-Api-Key", secret);
            }
        }

        public async Task<string> UploadImageAsync(IFormFile file, string folder = "products")
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    throw new ArgumentException("File is empty or null");
                }

                // Validate file type
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
                if (!allowedExtensions.Contains(extension))
                {
                    throw new ArgumentException($"File type {extension} is not allowed. Allowed types: {string.Join(", ", allowedExtensions)}");
                }

                // Validate file size (max 4MB)
                if (file.Length > 4 * 1024 * 1024)
                {
                    throw new ArgumentException("File size must be less than 4MB");
                }

                // Step 1: Request upload URL
                var appId = _configuration["UploadThing:AppId"];
                var requestUrl = $"{UploadThingApiUrl}/uploadFiles";

                var uploadRequest = new
                {
                    files = new[]
                    {
                        new
                        {
                            name = file.FileName,
                            size = file.Length,
                            type = file.ContentType
                        }
                    },
                    metadata = new
                    {
                        folder = folder
                    }
                };

                var requestContent = new StringContent(
                    JsonSerializer.Serialize(uploadRequest),
                    Encoding.UTF8,
                    "application/json"
                );

                var response = await _httpClient.PostAsync(requestUrl, requestContent);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError($"UploadThing API error: {responseContent}");
                    throw new Exception($"Failed to get upload URL: {response.StatusCode}");
                }

                var uploadResponse = JsonSerializer.Deserialize<UploadThingResponse>(responseContent);
                if (uploadResponse?.data == null || uploadResponse.data.Length == 0)
                {
                    throw new Exception("Invalid response from UploadThing API");
                }

                var uploadData = uploadResponse.data[0];

                // Step 2: Upload file to the provided URL
                using var fileStream = file.OpenReadStream();
                using var streamContent = new StreamContent(fileStream);
                streamContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

                var uploadFileResponse = await _httpClient.PutAsync(uploadData.url, streamContent);
                
                if (!uploadFileResponse.IsSuccessStatusCode)
                {
                    throw new Exception($"Failed to upload file: {uploadFileResponse.StatusCode}");
                }

                // Return the file URL
                return uploadData.fileUrl ?? $"https://utfs.io/f/{uploadData.key}";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading file to UploadThing");
                throw;
            }
        }

        public async Task<bool> DeleteImageAsync(string fileKey)
        {
            try
            {
                if (string.IsNullOrEmpty(fileKey))
                {
                    return false;
                }

                // Extract key from URL if full URL is provided
                if (fileKey.StartsWith("http"))
                {
                    var uri = new Uri(fileKey);
                    fileKey = uri.Segments.Last();
                }

                var deleteRequest = new
                {
                    fileKeys = new[] { fileKey }
                };

                var requestContent = new StringContent(
                    JsonSerializer.Serialize(deleteRequest),
                    Encoding.UTF8,
                    "application/json"
                );

                var response = await _httpClient.PostAsync($"{UploadThingApiUrl}/deleteFiles", requestContent);
                
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting file from UploadThing");
                return false;
            }
        }

        private class UploadThingResponse
        {
            public UploadData[]? data { get; set; }
        }

        private class UploadData
        {
            public string? key { get; set; }
            public string? url { get; set; }
            public string? fileUrl { get; set; }
        }
    }
}
