using Microsoft.AspNetCore.Mvc;
using MemeCreator.API.Models;
using MemeCreator.API.Services;

namespace MemeCreator.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MemeController : ControllerBase
    {
        private readonly IImageProcessingService _imageProcessingService;
        private readonly ILogger<MemeController> _logger;

        public MemeController(IImageProcessingService imageProcessingService, ILogger<MemeController> logger)
        {
            _imageProcessingService = imageProcessingService;
            _logger = logger;
        }

        [HttpPost("preview")]
        public async Task<IActionResult> GeneratePreview([FromBody] MemePreviewRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.ImageData))
                {
                    return BadRequest("Image data is required");
                }

                var imageBytes = await _imageProcessingService.GeneratePreviewAsync(request);
                return File(imageBytes, "image/png");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating meme preview");
                return StatusCode(500, "Error generating preview");
            }
        }

        [HttpPost("generate")]
        public async Task<IActionResult> GenerateMeme([FromBody] MemeRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.ImageData))
                {
                    return BadRequest("Image data is required");
                }

                var imageBytes = await _imageProcessingService.GenerateMemeAsync(request);
                return File(imageBytes, "image/png");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating meme");
                return StatusCode(500, "Error generating meme");
            }
        }
    }
}