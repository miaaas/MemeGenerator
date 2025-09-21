using MemeCreator.API.Models;

namespace MemeCreator.API.Services
{
    public interface IImageProcessingService
    {
        Task<byte[]> GenerateMemeAsync(MemeRequest request);
        Task<byte[]> GeneratePreviewAsync(MemePreviewRequest request);
    }
}
