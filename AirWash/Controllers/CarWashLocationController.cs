using AirWash.DTOs;
using AirWash.Services.Implmentation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace AirWash.Controllers
{
    public class CarWashLocationController : Controller
    {
        // GET: CarWashLocationController
        private readonly ILogger<CarWashLocationController> _logger;
        private readonly ICarWashLocationService _carWashLocationService;

        public CarWashLocationController(ICarWashLocationService carWashLocationService, ILogger<CarWashLocationController> logger)
        {
            _carWashLocationService = carWashLocationService;
            _logger = logger;
        }

        [HttpPost("create-car-wash-location")]
        public async Task<IActionResult> CreateCarWashLocationAsync([FromBody] CarWashLocationDto carWashLocationDto)
        {
            try
            {
                var createBookingResponse = await _carWashLocationService.CreateCarWashLoactionAsync(carWashLocationDto);
                if ( !createBookingResponse.isSuccess)
                {
                    _logger.LogInformation($"Failed to Complex.\nError from car wash location service: {createBookingResponse.responseMessage}");
                    return Ok($"Failed to create booking.\n response from service: {JsonConvert.SerializeObject(createBookingResponse)}");
                }

                if(createBookingResponse == null)
                {
                    _logger.LogInformation("Car wash location creation returned null object.");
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


    }
}
