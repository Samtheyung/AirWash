using AirWash.DTOs;

namespace AirWash.Responses
{
    public class CreateBookingResponse
    {
        public CreateBookingResponse()
        {
           // user = new UserDto();
            booking = new BookingDto();
        }
        //public UserDto user { get; set; }
        public BookingDto booking { get; set; }
        public UserDto user { get; set; }   
        public string responseMessage { get; set; }
        public bool isSuccess { get; set; }
    }
}
