namespace OrderManagementSystem.Services
{
    public class LocalImageService : IUploadThingService
    {
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<LocalImageService> _logger;

        public LocalImageService(IWebHostEnvironment environment, ILogger<LocalImageService> logger)
        {
            _environment = environment;
            _logger = logger;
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
                    throw new ArgumentException($"Type de fichier {extension} non autorisé. Types autorisés: {string.Join(", ", allowedExtensions)}");
                }

                // Validate file size (max 4MB)
                if (file.Length > 4 * 1024 * 1024)
                {
                    throw new ArgumentException("La taille du fichier doit être inférieure à 4MB");
                }

                // Create uploads directory if it doesn't exist
                var uploadsPath = Path.Combine(_environment.WebRootPath, "uploads", folder);
                if (!Directory.Exists(uploadsPath))
                {
                    Directory.CreateDirectory(uploadsPath);
                }

                // Generate unique filename
                var fileName = $"{Guid.NewGuid()}{extension}";
                var filePath = Path.Combine(uploadsPath, fileName);

                // Save file
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // Return relative URL
                return $"/uploads/{folder}/{fileName}";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading file locally");
                throw;
            }
        }

        public Task<bool> DeleteImageAsync(string fileUrl)
        {
            try
            {
                if (string.IsNullOrEmpty(fileUrl))
                {
                    return Task.FromResult(false);
                }

                // Convert URL to physical path
                var fileName = Path.GetFileName(fileUrl);
                var folder = Path.GetFileName(Path.GetDirectoryName(fileUrl));
                var filePath = Path.Combine(_environment.WebRootPath, "uploads", folder ?? "products", fileName);

                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    return Task.FromResult(true);
                }

                return Task.FromResult(false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting file locally");
                return Task.FromResult(false);
            }
        }
    }
}
