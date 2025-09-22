using System.ComponentModel.DataAnnotations;

namespace MemeCreator.API.Models
{
    public class MemeRequest
    {
        [Required]
        public string ImageData { get; set; } = string.Empty; // Base64 encoded image
        
        public string TopText { get; set; } = string.Empty;
        public string BottomText { get; set; } = string.Empty;
        public string FontFamily { get; set; } = "Arial";
        public int FontSize { get; set; } = 48;
        public string TextColor { get; set; } = "#FFFFFF";
        public string StrokeColor { get; set; } = "#000000";
        public int StrokeWidth { get; set; } = 4;
        public string TextAlign { get; set; } = "center";
        public int Padding { get; set; } = 20;
        public bool AllCaps { get; set; } = false;
        public string? WatermarkImage { get; set; }
        public string? WatermarkPosition { get; set; }
    }

    public class MemePreviewRequest : MemeRequest
    {
        public float ScaleDown { get; set; } = 0.05f; // 5% for preview
    }
}
