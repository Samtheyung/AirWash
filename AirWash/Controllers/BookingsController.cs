using AirWash.Models.Requests;
using AirWash.Services;
using AirWash.Services.Implmentation;
using Microsoft.AspNetCore.Mvc;

namespace AirWash.Controllers
{
    public class BookingsController : Controller
    {

        private readonly ILogger<BookingsController> _logger;
        private readonly IBookingService _bookingService;

        public BookingsController(IBookingService bookingService, ILogger<BookingsController> logger)
        {
            _bookingService = bookingService;
            _logger = logger;
        }
        // POST api/<UsersController>
        [HttpPost("create-booking")]
        public async Task<IActionResult> CreateBookingAsync([FromBody] CreateBookingRequest createBooking)
        {
            try
            {
                var createBookingResponse = await _bookingService.CreateBookingAsync(createBooking);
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
    }
}
