using AirWash.DTOs;
using AirWash.Services.Implmentation;
using Microsoft.AspNetCore.Mvc;

namespace AirWash.Controllers
{
    public class CarWashServiceController : Controller
    {
        private readonly ILogger<CarWashServiceController> _logger;
        private ICarWashServices _carWashServices;
        public CarWashServiceController(ILogger<CarWashServiceController> logger, ICarWashServices carWashServices)
        {
            _logger = logger;
            _carWashServices = carWashServices;
        }

        [HttpPost("create-car-wash-service")]
        public async Task<IActionResult> CreateCarWashService(CarWashServiceDto carWashServiceDto)
        {
            try
            {
                var result = await _carWashServices.CreateCarWashServiceAsync(carWashServiceDto);
                if (!result.isSuccess)
                {
                    _logger.LogDebug("Failed to create car wash service.");
                    return BadRequest(result.responseMessage);
                }
                if(result == null)
                {
                    _logger.LogDebug("Car wash service creation returned null.");
                    return StatusCode(500, "Car wash service creation failed.");
                }
                return Ok(result);

            }
            catch (Exception ex)
            {
                _logger.LogError($"An error occurred while creating car wash service: {ex.Message}");
                return StatusCode(500, "Internal server error");
            }

        }

        [HttpGet("get-all-car-wash-services")]
        public async Task<IActionResult> GetAllCarWashServices()
        {
            try
            {
                var result = await _carWashServices.GetAllCarWashServicesAsync();
                if (result == null)
                {
                    _logger.LogDebug("No car wash services found.");
                    return NotFound("No car wash services found.");
                }
                if (!result.Any())
                {
                    _logger.LogDebug("Car wash services list is empty.");
                    return NotFound($"Car wash services list is empty. Please add carwash service\n");
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"An error occurred while fetching all car wash services: {ex.Message}");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("get-car-wash-services-by-service-name-and-car-type")]
        public async Task<IActionResult> GetCarWashByServiceNameAndCarType([FromBody] string serviceName, string carType)
        {
            try
            {
                var result = await _carWashServices.GetCarWashServicesByServiceNameAndCarTypeAsync(serviceName, carType);
                if (result == null)
                {
                    _logger.LogDebug("No car wash service found for the given service name and car type.");
                    return NotFound("No car wash service found for the given service name and car type.");
                }
                if(!result.isSuccess)
                {
                    _logger.LogDebug("Failed to retrieve car wash service.");
                    return BadRequest(result.responseMessage);
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError($"An error occurred while fetching car wash service by service name and car type: {ex.Message}");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
