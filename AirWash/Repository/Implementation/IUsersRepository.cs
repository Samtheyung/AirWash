using AirWash.DTOs;
using AirWash.Models;

namespace AirWash.Repository.Implmentation
{
    public interface IUsersRepository
    {
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<User> GetUserByIdAsync(int id);

        Task<IEnumerable<User?>> GetUserByNameAsync(string name);
        Task<IEnumerable<User?>> GetUserByPhoneAsync(string phoneNumber);
        Task<IEnumerable<User?>> GetUserByEmailAsync(string email);
        Task<User> CreateUserAsync(UserDto user);
        Task<bool> DeleteUserAsync(int id);
    }
}
