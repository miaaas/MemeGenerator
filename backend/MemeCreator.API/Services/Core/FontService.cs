using SixLabors.Fonts;
using System.Linq;

namespace MemeCreator.API.Services.Core
{
    public class FontService : IFontService
    {
        private readonly FontCollection _fontCollection;
        private readonly ILogger<FontService> _logger;

        public FontService(ILogger<FontService> logger)
        {
            _logger = logger;
            _fontCollection = new FontCollection();
            _fontCollection.AddSystemFonts();
            
            _logger.LogInformation($"Available fonts: {string.Join(", ", _fontCollection.Families.Select(f => f.Name))}");
        }

        public Font GetFont(string fontFamily, int fontSize)
        {
            try
            {
                var family = _fontCollection.Get(fontFamily);
                _logger.LogInformation($"Using requested font: {fontFamily}");
                return family.CreateFont(fontSize, FontStyle.Bold);
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"Font '{fontFamily}' not found: {ex.Message}");
                
                if (_fontCollection.Families.Any())
                {
                    var fallbackFamily = _fontCollection.Families.First();
                    _logger.LogInformation($"Using fallback font: {fallbackFamily.Name}");
                    return fallbackFamily.CreateFont(fontSize, FontStyle.Bold);
                }
                else
                {
                    throw new InvalidOperationException("No fonts available for text rendering");
                }
            }
        }

        public IEnumerable<string> GetAvailableFonts()
        {
            return _fontCollection.Families.Select(f => f.Name);
        }

        public bool IsFontAvailable(string fontFamily)
        {
            try
            {
                _fontCollection.Get(fontFamily);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
