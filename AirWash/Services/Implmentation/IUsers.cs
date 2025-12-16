using AirWash.DTOs;
using AirWash.Models;

namespace AirWash.Services.Implmentation
{
    public interface IUsers
    {
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<int> GetUserByIdAsync(int id);

        Task<IEnumerable<User>> GetUserByNameAsync(string name);
        Task<IEnumerable<User>> GetUserByPhoneAsync(string phoneNumber);
        Task<IEnumerable<User>> GetUserByEmailAsync(string email);
        Task<User> CreateUserAsync(User user);
        Task<bool> DeleteUserAsync(int id);
    }
}
