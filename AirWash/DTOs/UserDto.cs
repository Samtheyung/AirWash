using AirWash.Models;

namespace AirWash.DTOs
{
    public class UserDto
    {
        public UserDto()
        {
            user = new List<User?>();
        }

        public List<User?> user { get; set; }
        public bool isSuccess { get; set; }

    }
}
