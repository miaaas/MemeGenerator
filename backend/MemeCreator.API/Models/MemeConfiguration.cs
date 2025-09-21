using System.ComponentModel.DataAnnotations;

namespace MemeCreator.API.Models
{
    public class MemeConfiguration
    {
        public int Id { get; set; }
        
        [Required]
        public string TopText { get; set; } = string.Empty;
        
        [Required]
        public string BottomText { get; set; } = string.Empty;
        
        [Required]
        public string FontFamily { get; set; } = "Impact";
        
        public int FontSize { get; set; } = 48;
        
        [Required]
        public string TextColor { get; set; } = "#FFFFFF";
        
        [Required]
        public string StrokeColor { get; set; } = "#000000";
        
        public int StrokeWidth { get; set; } = 2;
        
        public string TextAlign { get; set; } = "center";
        
        public int Padding { get; set; } = 20;
        
        public bool AllCaps { get; set; } = true;
        
        public string? WatermarkImage { get; set; } // Base64 encoded image
        
        public string? WatermarkPosition { get; set; } = "bottom-right";
        
        public float ScaleDown { get; set; } = 0.05f; // 5% for preview
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }

}
