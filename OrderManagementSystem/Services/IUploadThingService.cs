namespace OrderManagementSystem.Services
{
    public interface IUploadThingService
    {
        Task<string> UploadImageAsync(IFormFile file, string folder = "products");
        Task<bool> DeleteImageAsync(string fileKey);
    }
}
