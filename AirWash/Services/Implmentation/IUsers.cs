using AirWash.DTOs;
using AirWash.Models;

namespace AirWash.Services.Implmentation
{
    public interface IUsers
    {
        Task<IEnumerable<UserDto>> GetAllUsersAsync();
        Task<UserDto> GetUserByIdAsync(int id);

        Task<IEnumerable<UserDto>> GetUserByNameAsync(string name);
        Task<IEnumerable<UserDto>> GetUserByPhoneAsync(string phoneNumber);
        Task<IEnumerable<UserDto>> GetUserByEmailAsync(string email);
        Task<UserDto> CreateUserAsync(CreateUserRequest user);
        Task<bool> DeleteUserAsync(int id);
    }
}
