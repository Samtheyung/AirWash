using AirWash.DTOs;
using AirWash.Models;
using AirWash.Repository.Implmentation;
using AirWash.Services;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AirWash.Repository
{
    public class UserRepository : IUsersRepository
    {
       // private readonly IUsersRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<UserRepository> _logger;
        private readonly CarWashDbContext _dbContext;

        public UserRepository(ILogger<UserRepository> logger, CarWashDbContext dbContext)
        {
            //_userRepository = userRepository;
            _logger = logger;
            _dbContext = dbContext;
        }


        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            var userResponse = new List<UserDto>();
            _logger.LogInformation("Fetching all users.");
            var getAllUsers = await _dbContext.Users.ToListAsync();

            if (getAllUsers == null || getAllUsers.Count < 1)
            {
                _logger.LogInformation("No users found.");
                return Enumerable.Empty<User>();
            }
            _logger.LogInformation("Users retrieved successfully.");
            return getAllUsers;
        }

        public async Task<User> GetUserByIdAsync(int id)
        {
            _logger.LogInformation($"Fetching user with ID: {id}");
            //var user = await _dbContext.Users.Include(u => u.Cars).Include(u => u.Bookings).FirstOrDefaultAsync(u => u.UserId == id);
            var user = await _dbContext.Users.Include(u => u.Bookings).FirstOrDefaultAsync(u => u.UserId == id);

            if (user == null)
            {
                _logger.LogInformation($"User with ID: {id} not found.");
                return user;
            }
            _logger.LogInformation($"User with ID: {id} retrieved successfully.");
            return user;
        }

        public async Task<IEnumerable<User?>> GetUserByNameAsync(string name)
        {
            _logger.LogInformation($"Fetching user with Name: {name}");
            //var user = await _dbContext.Users.Include(u => u.Cars).Include(u => u.Bookings).Where(u => u.Name.Equals(name)).ToListAsync();
            var user = await _dbContext.Users.Include(u => u.Bookings).Where(u => u.Name.Equals(name)).ToListAsync();

            if (!user.Any())
            {
                _logger.LogInformation($"User with name: {name} not found.");
                return Enumerable.Empty<User?>();
            }
            _logger.LogInformation($"User with name: {name} retrieved successfully.");
            return  user;
        }

        public async Task<IEnumerable<User?>> GetUserByPhoneAsync(string phoneNumber)
        {
            _logger.LogInformation($"Fetching user with phoneNumber: {phoneNumber}");
            //var user = await _dbContext.Users.Include(u => u.Cars).Include(u => u.Bookings).Where(u => u.Phone == phoneNumber).ToListAsync();
            var user = await _dbContext.Users.Include(u => u.Bookings).Where(u => u.Phone == phoneNumber).ToListAsync();

            if (!user.Any())
            {
                _logger.LogInformation($"User with phoneNumber: {phoneNumber} not found.");
                return Enumerable.Empty<User?>();
            }
            _logger.LogInformation($"User with phoneNumber: {phoneNumber} retrieved successfully.");
            return user;
        }

        public async Task<IEnumerable<User?>> GetUserByEmailAsync(string email)
        {
            _logger.LogInformation($"Fetching user with email: {email}");
            var user = await _dbContext.Users.Include(u => u.Bookings).Where(u => u.Email.Equals(email)).ToListAsync();

            if (!user.Any())
            {
                _logger.LogInformation($"User with email: {email} not found.");
                return Enumerable.Empty<User?>();
            }
            _logger.LogInformation($"User with email: {email} retrieved successfully.");
            return user;
        }

        public async Task<User> CreateUserAsync(User user)
        {
            _logger.LogInformation("Creating a new user.");
            //var mappedUser = _mapper.Map<User>(user);
            //_dbContext.Users.Add(mappedUser);
            var addUser = _dbContext.Users.Add(user);
            if(addUser == null)
            {
                _logger.LogError("Failed to add user to the database context.");
                return null ;
            }
            var createUser = await _dbContext.SaveChangesAsync();
            if (createUser <= 0)
            {
                _logger.LogError("Failed to save new user to database.");

                return null;
            }

            _logger.LogInformation($"User created with ID: {user.UserId}");

            //var userResponse = await _dbContext.Users.FirstOrDefaultAsync(u => u.UserId == user.UserId);
            return user;
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.UserId == id);
            _logger.LogInformation($"Attempting to delete user with ID: {id}");
            if (user == null)
            {
                _logger.LogWarning($"User with ID: {id} not found.");
                return false;
            }

            _logger.LogInformation($"User with ID: {id} found. Proceeding with deletion.");
            _dbContext.Users.Remove(user);
            var deleteUser = await _dbContext.SaveChangesAsync();
            if (deleteUser <= 0)
            {
                _logger.LogError($"Failed to delete user with ID: {id}");
                return false;
            }
            _logger.LogInformation($"User with ID: {id} deleted successfully.");
            return true;

        }
    }
}
