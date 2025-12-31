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
        public string Color { get; set; }
        public CarWashServiceDto CarWashService { get; set; } = new CarWashServiceDto();
        public CarWashLocationDto CarWashLocation { get; set; } = new CarWashLocationDto();
        public bool isSuccess { get; set; }
        public string responseMessage { get; set; }


        // Foreign Key
        //public ICollection<UserDto> User { get; set; }
    }
}
