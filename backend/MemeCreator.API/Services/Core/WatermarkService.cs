using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using MemeCreator.API.Models;
using System.Linq;

namespace MemeCreator.API.Services.Core
{
    public class WatermarkService : IWatermarkService
    {
        private readonly ILogger<WatermarkService> _logger;

        public WatermarkService(ILogger<WatermarkService> logger)
        {
            _logger = logger;
        }

        public async Task DrawWatermarkAsync(Image image, MemeConfiguration config, float scale)
        {
            if (string.IsNullOrEmpty(config.WatermarkImage)) return;

            try
            {
                var base64Data = config.WatermarkImage.Split(',').Last();
                var watermarkBytes = Convert.FromBase64String(base64Data);

                using (var watermarkImage = Image.Load(watermarkBytes))
                {
                    // Scale watermark relative to the main image and original watermark size
                    var watermarkScale = Math.Min(0.15f, 150f / Math.Max(watermarkImage.Width, watermarkImage.Height));
                    var scaledWatermarkWidth = (int)(watermarkImage.Width * watermarkScale * scale);
                    var scaledWatermarkHeight = (int)(watermarkImage.Height * watermarkScale * scale);

                    watermarkImage.Mutate(x => x.Resize(new ResizeOptions
                    {
                        Size = new Size(scaledWatermarkWidth, scaledWatermarkHeight),
                        Mode = ResizeMode.Max
                    }));

                    var position = GetWatermarkPosition(image.Width, image.Height, scaledWatermarkWidth, scaledWatermarkHeight, config.WatermarkPosition);

                    image.Mutate(ctx => ctx.DrawImage(watermarkImage, position, 0.8f)); // 80% opacity
                }
            }
            catch (Exception ex)
            {
                // Log error but don't fail the entire operation
                _logger.LogWarning($"Error drawing watermark: {ex.Message}");
            }
        }

        private Point GetWatermarkPosition(int imageWidth, int imageHeight, int watermarkWidth, int watermarkHeight, string? position)
        {
            var margin = 10;
            return position?.ToLower() switch
            {
                "top-right" => new Point(imageWidth - watermarkWidth - margin, margin),
                "bottom-left" => new Point(margin, imageHeight - watermarkHeight - margin),
                "bottom-right" => new Point(imageWidth - watermarkWidth - margin, imageHeight - watermarkHeight - margin),
                _ => new Point(margin, margin) // top-left default
            };
        }
    }
}
