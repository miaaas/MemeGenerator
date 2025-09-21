using SixLabors.ImageSharp;
using MemeCreator.API.Models;

namespace MemeCreator.API.Services.Core
{
    public interface IWatermarkService
    {
        Task DrawWatermarkAsync(Image image, MemeConfiguration config, float scale);
    }
}
