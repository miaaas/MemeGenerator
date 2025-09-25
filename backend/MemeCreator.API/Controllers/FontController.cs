using Microsoft.AspNetCore.Mvc;
using MemeCreator.API.Services.Core;

namespace MemeCreator.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FontController : ControllerBase
    {
        private readonly IFontService _fontService;
        private readonly ILogger<FontController> _logger;

        public FontController(IFontService fontService, ILogger<FontController> logger)
        {
            _fontService = fontService;
            _logger = logger;
        }

        [HttpGet("available")]
        public IActionResult GetAvailableFonts()
        {
            try
            {
                var fonts = _fontService.GetAvailableFonts();
                _logger.LogInformation($"Returning {fonts.Count()} available fonts");
                return Ok(fonts);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting available fonts");
                return StatusCode(500, "Error getting available fonts");
            }
        }
    }
}
