using AirWash.DTOs;

namespace AirWash.Responses
{
    public class CreateUserResponse
    {

        public UserDto User { get; set; }
        public string responseMessage { get; set; }
        public bool isSuccess { get; set; }
    }
}
