using AirWash.Models;

namespace AirWash.DTOs
{
    public class UserDto
    {
        //public UserDto()
        //{
        //    user = new List<User?>();
        //}

        //public List<User?> user { get; set; }

        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public bool isSuccess { get; set; }
        public string responseMessage { get; set; }

        // Navigation properties
        public ICollection<Car> Cars { get; set; }
        public ICollection<Booking> Bookings { get; set; }

    }
}
