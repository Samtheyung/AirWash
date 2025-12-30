using AirWash.DTOs;
using AirWash.Models.Requests;
using AirWash.Responses;

namespace AirWash.Services.Implmentation
{
    public interface IUsers
    {
        Task<IEnumerable<UserDto>> GetAllUsersAsync();
        Task<UserDto> GetUserByIdAsync(int id);

        Task<IEnumerable<UserDto>> GetUserByNameAsync(string name);
        Task<IEnumerable<UserDto>> GetUserByPhoneAsync(string phoneNumber);
        Task<IEnumerable<UserDto>> GetUserByEmailAsync(string email);
        Task<CreateUserResponse> CreateUserAsync(UserDto user);
        Task<bool> DeleteUserAsync(int id);
    }
}
