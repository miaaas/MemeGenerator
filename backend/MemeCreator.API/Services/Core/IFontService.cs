using SixLabors.Fonts;

namespace MemeCreator.API.Services.Core
{
    public interface IFontService
    {
        Font GetFont(string fontFamily, int fontSize);
        IEnumerable<string> GetAvailableFonts();
        bool IsFontAvailable(string fontFamily);
    }
}
 