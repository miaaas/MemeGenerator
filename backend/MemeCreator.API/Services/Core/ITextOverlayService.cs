using SixLabors.ImageSharp;
using MemeCreator.API.Models;

namespace MemeCreator.API.Services.Core
{
    public interface ITextOverlayService
    {
        Task DrawTextOverlaysAsync(Image image, MemeConfiguration config, float scale);
    }
}
