using AirWash.DTOs;
using AirWash.Models.Requests;
using AirWash.Services;
using AirWash.Services.Implmentation;
using Microsoft.AspNetCore.Mvc;

namespace AirWash.Controllers
{
    public class ComplexController : Controller
    {

        private readonly ILogger<ComplexController> _logger;
        private readonly IComplexService _complexService;

        public ComplexController(IComplexService complexService, ILogger<ComplexController> logger)
        {
            _complexService = complexService;
            _logger = logger;
        }

        [HttpPost("create-complex")]
        public async Task<IActionResult> CreateComplexAsync([FromBody] ComplexTableDto complex)
        {
            try
            {
                var createBookingResponse = await _complexService.CreateComplexAsync(complex);
                if (createBookingResponse == null || !createBookingResponse.isSuccess)
                {
                    _logger.LogInformation("Failed to create booking.");
                    return BadRequest("Failed to create booking.");
                }
                return Ok(createBookingResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while trying to create booking, \nException: {ex.InnerException.Message}");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("get-all-complexes")]
        public async Task<IActionResult> GetAllComplexesAsync()
        {
            try
            {
                var getAllComplexesResponse = await _complexService.GetAllComplexesAsync();
                if (getAllComplexesResponse == null || !getAllComplexesResponse.Any())
                {
                    _logger.LogInformation("No complexes found.");
                    return NotFound("No complexes found.");
                }
                return Ok(getAllComplexesResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while trying to get all complexes, \nException: {ex.InnerException.Message}");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
