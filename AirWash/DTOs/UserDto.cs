using AirWash.Models;

namespace AirWash.DTOs
{
    public class UserDto
    {
        public UserDto()
        {
           // Bookings = new List<BookingDto>();
            Cars = new List<CarDto>();
        }

        //public List<User?> user { get; set; }

        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public bool isSuccess { get; set; }
        public string responseMessage { get; set; }

        // Navigation properties
        public ICollection<CarDto> Cars { get; set; }
       // public ICollection<BookingDto> Bookings { get; set; }

    }
}
