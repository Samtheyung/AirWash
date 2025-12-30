using AirWash.DTOs;

namespace AirWash.Models.Requests
{
    public class CreateBookingRequest
    {
        public UserDto user { get; set; }
        public BookingDto booking { get; set; }

    }
}
