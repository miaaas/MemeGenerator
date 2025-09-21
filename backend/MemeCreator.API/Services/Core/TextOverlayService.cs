using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.Processing;
using SixLabors.Fonts;
using SixLabors.ImageSharp.Drawing;
using MemeCreator.API.Models;

namespace MemeCreator.API.Services.Core
{
    public class TextOverlayService : ITextOverlayService
    {
        private readonly IFontService _fontService;
        private readonly ILogger<TextOverlayService> _logger;

        public TextOverlayService(IFontService fontService, ILogger<TextOverlayService> logger)
        {
            _fontService = fontService;
            _logger = logger;
        }

        public async Task DrawTextOverlaysAsync(Image image, MemeConfiguration config, float scale)
        {
            var scaledFontSize = (int)(config.FontSize * scale);
            var scaledPadding = (int)(config.Padding * scale);
            var scaledStrokeWidth = (int)(config.StrokeWidth * scale);

            _logger.LogInformation($"Drawing text with font: {config.FontFamily}, size: {scaledFontSize}");

            var font = _fontService.GetFont(config.FontFamily, scaledFontSize);
            var textColor = ParseColor(config.TextColor);
            var strokeColor = ParseColor(config.StrokeColor);

            // Draw top text
            if (!string.IsNullOrEmpty(config.TopText))
            {
                var topText = config.AllCaps ? config.TopText.ToUpper() : config.TopText;
                await DrawTextWithStrokeAsync(image, topText, font, textColor, strokeColor, scaledStrokeWidth,
                    scaledPadding, true, config.TextAlign);
            }

            // Draw bottom text
            if (!string.IsNullOrEmpty(config.BottomText))
            {
                var bottomText = config.AllCaps ? config.BottomText.ToUpper() : config.BottomText;
                await DrawTextWithStrokeAsync(image, bottomText, font, textColor, strokeColor, scaledStrokeWidth,
                    scaledPadding, false, config.TextAlign);
            }
        }

        private async Task DrawTextWithStrokeAsync(Image image, string text, Font font, Color textColor,
            Color strokeColor, int strokeWidth, int padding, bool isTop, string textAlign)
        {
            var textOptions = new RichTextOptions(font)
            {
                HorizontalAlignment = GetHorizontalAlignment(textAlign),
                VerticalAlignment = isTop ? VerticalAlignment.Top : VerticalAlignment.Bottom,
                Origin = new PointF(image.Width / 2f, isTop ? padding : image.Height - padding),
                WrappingLength = image.Width - (padding * 2)
            };

            // Draw stroke
            if (strokeWidth > 0)
            {
                for (int x = -strokeWidth; x <= strokeWidth; x++)
                {
                    for (int y = -strokeWidth; y <= strokeWidth; y++)
                    {
                        if (x != 0 || y != 0)
                        {
                            var strokeOptions = textOptions;
                            strokeOptions.Origin = new PointF(textOptions.Origin.X + x, textOptions.Origin.Y + y);
                            image.Mutate(ctx => ctx.DrawText(strokeOptions, text, strokeColor));
                        }
                    }
                }
            }

            // Draw text
            image.Mutate(ctx => ctx.DrawText(textOptions, text, textColor));
        }

        private HorizontalAlignment GetHorizontalAlignment(string textAlign)
        {
            return textAlign?.ToLower() switch
            {
                "left" => HorizontalAlignment.Left,
                "right" => HorizontalAlignment.Right,
                _ => HorizontalAlignment.Center
            };
        }

        private Color ParseColor(string hexColor)
        {
            return Color.ParseHex(hexColor);
        }
    }
}
