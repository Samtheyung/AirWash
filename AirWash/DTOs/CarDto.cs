using AirWash.Models;

namespace AirWash.DTOs
{
    public class CarDto
    {
        public CarDto()
        {
            //User = new List<UserDto>();
        }
        public string RegistrationNumber { get; set; }
        public string Type { get; set; }
        public string Make { get; set; }
        public string Model { get; set; }
        public bool isSuccess { get; set; }

        // Foreign Key
        //public ICollection<UserDto> User { get; set; }
    }
}
