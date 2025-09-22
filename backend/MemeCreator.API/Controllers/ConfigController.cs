using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MemeCreator.API.Data;
using MemeCreator.API.Models;

namespace MemeCreator.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConfigController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ConfigController> _logger;

        public ConfigController(ApplicationDbContext context, ILogger<ConfigController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpPost]
        public async Task<ActionResult<MemeConfiguration>> CreateConfiguration([FromBody] MemeConfiguration config)
        {
            try
            {
                // Create new configuration without ID
                var newConfig = new MemeConfiguration
                {
                    TopText = config.TopText,
                    BottomText = config.BottomText,
                    FontFamily = config.FontFamily,
                    FontSize = config.FontSize,
                    TextColor = config.TextColor,
                    StrokeColor = config.StrokeColor,
                    StrokeWidth = config.StrokeWidth,
                    TextAlign = config.TextAlign,
                    Padding = config.Padding,
                    AllCaps = config.AllCaps,
                    WatermarkImage = config.WatermarkImage,
                    WatermarkPosition = config.WatermarkPosition,
                    ScaleDown = config.ScaleDown,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.MemeConfigurations.Add(newConfig);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetConfiguration), new { id = newConfig.Id }, newConfig);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating configuration");
                return StatusCode(500, "Error creating configuration");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MemeConfiguration>> GetConfiguration(int id)
        {
            try
            {
                var config = await _context.MemeConfigurations.FindAsync(id);
                
                if (config == null)
                {
                    return NotFound();
                }

                return config;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving configuration");
                return StatusCode(500, "Error retrieving configuration");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateConfiguration(int id, [FromBody] MemeConfiguration config)
        {
            try
            {
                if (id != config.Id)
                {
                    return BadRequest();
                }

                var existingConfig = await _context.MemeConfigurations.FindAsync(id);
                if (existingConfig == null)
                {
                    return NotFound();
                }

                // Update properties
                existingConfig.TopText = config.TopText;
                existingConfig.BottomText = config.BottomText;
                existingConfig.FontFamily = config.FontFamily;
                existingConfig.FontSize = config.FontSize;
                existingConfig.TextColor = config.TextColor;
                existingConfig.StrokeColor = config.StrokeColor;
                existingConfig.StrokeWidth = config.StrokeWidth;
                existingConfig.TextAlign = config.TextAlign;
                existingConfig.Padding = config.Padding;
                existingConfig.AllCaps = config.AllCaps;
                existingConfig.WatermarkImage = config.WatermarkImage;
                existingConfig.WatermarkPosition = config.WatermarkPosition;
                existingConfig.ScaleDown = config.ScaleDown;
                existingConfig.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return Ok(existingConfig);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating configuration");
                return StatusCode(500, "Error updating configuration");
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MemeConfiguration>>> GetConfigurations()
        {
            try
            {
                var configs = await _context.MemeConfigurations
                    .OrderByDescending(c => c.UpdatedAt)
                    .ToListAsync();

                return configs;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving configurations");
                return StatusCode(500, "Error retrieving configurations");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteConfiguration(int id)
        {
            try
            {
                var config = await _context.MemeConfigurations.FindAsync(id);
                if (config == null)
                {
                    return NotFound();
                }

                _context.MemeConfigurations.Remove(config);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting configuration");
                return StatusCode(500, "Error deleting configuration");
            }
        }
    }
}
