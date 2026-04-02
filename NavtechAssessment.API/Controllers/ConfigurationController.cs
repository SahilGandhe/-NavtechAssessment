using Microsoft.AspNetCore.Mvc;
using NavtechAssessment.Core.DTOs;
using NavtechAssessment.Core.Interfaces;

namespace NavtechAssessment.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConfigurationController : ControllerBase
    {
        private readonly IConfigurationService _service;
        private readonly ILogger<ConfigurationController> _logger;

        public ConfigurationController(IConfigurationService service,
                                       ILogger<ConfigurationController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet("{entity}")]
        public async Task<IActionResult> GetConfiguration(string entity)
        {
            if (string.IsNullOrWhiteSpace(entity))
                return BadRequest("Entity name is required.");

            try
            {
                var result = await _service.GetConfigurationAsync(entity);
                if (result == null || !result.Any())
                    return NotFound($"No configuration found for entity: {entity}");

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetConfiguration");
                return StatusCode(500, "An internal error occurred.");
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveConfiguration(
            [FromBody] List<SaveConfigRequestDto> request)
        {
            if (request == null || !request.Any())
                return BadRequest("Request body is empty or invalid.");

            try
            {
                var saved = await _service.SaveConfigurationAsync(request);
                return Ok(new { Message = $"{saved} field(s) saved successfully." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in SaveConfiguration");
                return StatusCode(500, "An internal error occurred.");
            }
        }
    }
}