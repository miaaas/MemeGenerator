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

        public TextOverlayService(IFontService fontService)
        {
            _fontService = fontService;
        }

        public async Task DrawTextOverlaysAsync(Image image, MemeConfiguration config, float scale)
        {
            var scaledFontSize = (int)(config.FontSize * scale);
            var scaledPadding = (int)(config.Padding * scale);
            var scaledStrokeWidth = (int)(config.StrokeWidth * scale);

            var font = _fontService.GetFont(config.FontFamily, scaledFontSize);
            var textColor = ParseColor(config.TextColor);
            var strokeColor = ParseColor(config.StrokeColor);

            if (!string.IsNullOrEmpty(config.TopText))
            {
                var topText = config.AllCaps ? config.TopText.ToUpper() : config.TopText;
                await DrawTextWithStrokeAsync(image, topText, font, textColor, strokeColor, scaledStrokeWidth,
                    scaledPadding, true, config.TextAlign);
            }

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
                VerticalAlignment = VerticalAlignment.Center,
                Origin = new PointF(image.Width / 2f, isTop ? padding : image.Height - padding),
                WrappingLength = image.Width - (2 * padding)
            };

            if (strokeWidth > 0)
            {
                var textSize = TextMeasurer.MeasureAdvance(text, textOptions);
                var widthPadding = strokeWidth;
                var heightPadding = font.Size / 4;
                
                var backgroundRect = new RectangleF(
                    textOptions.Origin.X - textSize.Width / 2 - widthPadding,
                    textOptions.Origin.Y - textSize.Height / 2 - heightPadding,
                    textSize.Width + (widthPadding * 2),
                    textSize.Height + (heightPadding * 2)
                );
                
                if (textAlign?.ToLower() == "right")
                {
                    backgroundRect.X = textOptions.Origin.X - widthPadding;
                }
                else if (textAlign?.ToLower() == "left")
                {
                    backgroundRect.X = textOptions.Origin.X - textSize.Width - widthPadding;
                }
                
                image.Mutate(ctx => ctx.Fill(strokeColor, backgroundRect));
            }

            image.Mutate(ctx => ctx.DrawText(textOptions, text, textColor));
        }

        private HorizontalAlignment GetHorizontalAlignment(string textAlign)
        {
            return textAlign?.ToLower() switch
            {
                "right" => HorizontalAlignment.Left,
                "left" => HorizontalAlignment.Right,
                _ => HorizontalAlignment.Center
            };
        }

        private Color ParseColor(string hexColor)
        {
            return Color.ParseHex(hexColor);
        }
    }
}