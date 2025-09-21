using MemeCreator.API.Models;
using MemeCreator.API.Services.Core;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;

namespace MemeCreator.API.Services
{
    public class ImageProcessingService : IImageProcessingService
    {
        private readonly ITextOverlayService _textOverlayService;
        private readonly IWatermarkService _watermarkService;
        private readonly ILogger<ImageProcessingService> _logger;

        public ImageProcessingService(
            ITextOverlayService textOverlayService,
            IWatermarkService watermarkService,
            ILogger<ImageProcessingService> logger)
        {
            _textOverlayService = textOverlayService;
            _watermarkService = watermarkService;
            _logger = logger;
        }

        public async Task<byte[]> GenerateMemeAsync(MemeRequest request)
        {
            return await ProcessImageAsync(request.ImageData, request, 1.0f);
        }

        public async Task<byte[]> GeneratePreviewAsync(MemePreviewRequest request)
        {
            return await ProcessImageAsync(request.ImageData, request, request.ScaleDown);
        }

        private async Task<byte[]> ProcessImageAsync(string imageData, object config, float scale)
        {
            // Remove data URL prefix if present
            if (imageData.Contains(","))
            {
                imageData = imageData.Split(',')[1];
            }
            
            var imageBytes = Convert.FromBase64String(imageData);
            using var image = Image.Load(imageBytes);

            var configObj = GetConfigFromRequest(config);
            
            // Scale image for preview
            if (scale < 1.0f)
            {
                var newWidth = (int)(image.Width * scale);
                var newHeight = (int)(image.Height * scale);
                image.Mutate(x => x.Resize(new ResizeOptions
                {
                    Size = new Size(newWidth, newHeight),
                    Mode = ResizeMode.Max //preserve aspect ratio
                }));
            }

            // Use core services
            await _textOverlayService.DrawTextOverlaysAsync(image, configObj, scale);
            await _watermarkService.DrawWatermarkAsync(image, configObj, scale);

            using var memoryStream = new MemoryStream();
            await image.SaveAsPngAsync(memoryStream);
            return memoryStream.ToArray();
        }

        private MemeConfiguration GetConfigFromRequest(object request)
        {
            if (request is MemeRequest memeRequest)
            {
                return new MemeConfiguration
                {
                    TopText = memeRequest.TopText,
                    BottomText = memeRequest.BottomText,
                    FontFamily = memeRequest.FontFamily,
                    FontSize = memeRequest.FontSize,
                    TextColor = memeRequest.TextColor,
                    StrokeColor = memeRequest.StrokeColor,
                    StrokeWidth = memeRequest.StrokeWidth,
                    TextAlign = memeRequest.TextAlign,
                    Padding = memeRequest.Padding,
                    AllCaps = memeRequest.AllCaps,
                    WatermarkImage = memeRequest.WatermarkImage,
                    WatermarkPosition = memeRequest.WatermarkPosition
                };
            }
            else if (request is MemePreviewRequest previewRequest)
            {
                return new MemeConfiguration
                {
                    TopText = previewRequest.TopText,
                    BottomText = previewRequest.BottomText,
                    FontFamily = previewRequest.FontFamily,
                    FontSize = previewRequest.FontSize,
                    TextColor = previewRequest.TextColor,
                    StrokeColor = previewRequest.StrokeColor,
                    StrokeWidth = previewRequest.StrokeWidth,
                    TextAlign = previewRequest.TextAlign,
                    Padding = previewRequest.Padding,
                    AllCaps = previewRequest.AllCaps,
                    WatermarkImage = previewRequest.WatermarkImage,
                    WatermarkPosition = previewRequest.WatermarkPosition
                };
            }

            return new MemeConfiguration();
        }

    }
}
