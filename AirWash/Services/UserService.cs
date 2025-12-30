using AirWash.DTOs;
using AirWash.Models;
using AirWash.Models.Requests;
using AirWash.Repository;
using AirWash.Repository.Implmentation;
using AirWash.Responses;
using AirWash.Services.Implmentation;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AirWash.Services
{
    public class UserService : IUsers
    {
        private readonly IUsersRepository _userRepository;
        //private readonly IBookingRepository _bookingRepository; 
        private readonly IMapper _mapper;
        private readonly ILogger<UserService> _logger;
        private readonly CarWashDbContext _dbContext;
        //private readonly IBookingService _bookingService;

        //IEnumerable<UserDto> userResponse1 = new IEnumerable<UserDto>();
        public UserService(IUsersRepository userRepository, IMapper mapper, ILogger<UserService> logger)
        {
            _userRepository = userRepository;
            //_bookingService = bookingService;   
            //_bookingRepository = bookingRepository;
            _mapper = mapper;
            _logger = logger;

        }

        public async Task<CreateUserResponse> CreateUserAsync(UserDto userdto)
        {
            CreateUserResponse userResponse = new CreateUserResponse();

            try
            {
                
                var user = _mapper.Map<User>(userdto);


                var createUser = await _userRepository.CreateUserAsync(user);
                if (createUser == null)
                {
                    userResponse.isSuccess = false;
                    _logger.LogError("Failed to create user.");
                    return userResponse;
                }

                var mappedUser = _mapper.Map<UserDto>(createUser);
                userResponse.User = mappedUser;
                userResponse.isSuccess = true;
                userResponse.responseMessage = "User created successfully.";
                return userResponse;


            }
            catch (Exception ex) {


                userResponse.isSuccess = false;
                userResponse.responseMessage = $"Error while trying to create user, \nException: {ex.InnerException.Message}";
                //userResponse.Booking = null;
                userResponse.User = null;

                return userResponse;
            }
            

        }



        public async Task<bool> DeleteUserAsync(int id)
        {

            var deleteUser = await _userRepository.DeleteUserAsync(id);
            if (deleteUser == null)
            {
                return false;
            }
            return true;
        }

        public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
        {
            try
            {
                UserDto userResponse = new UserDto();

                var users = await _userRepository.GetAllUsersAsync();
                if (users == null || !users.Any())
                {
                    _logger.LogInformation("No users found.");
                    return Enumerable.Empty<UserDto>();
                }
                var mappedUsers = _mapper.Map<IEnumerable<UserDto>>(users);
                if (mappedUsers == null || !mappedUsers.Any())
                {
                    _logger.LogInformation("Mapping resulted in no users.");
                    return Enumerable.Empty<UserDto>();
                }
                _logger.LogInformation("Users retrieved and mapped successfully.");
                return mappedUsers;

            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while trying to get all users, \nException: {ex.InnerException.Message}");
                return Enumerable.Empty<UserDto>(); ;

            }
            
        }

        public async Task<IEnumerable<UserDto>> GetUserByEmailAsync(string email)
        {
            try
            {
                var users = await _userRepository.GetUserByEmailAsync(email);
                if (users == null || !users.Any())
                {
                    _logger.LogInformation("No users found.");
                    return Enumerable.Empty<UserDto>();
                }
                var mappedUsers = _mapper.Map<IEnumerable<UserDto>>(users);
                if (mappedUsers == null || !mappedUsers.Any())
                {
                    _logger.LogInformation("Mapping resulted in no users.");
                    return Enumerable.Empty<UserDto>();
                }
                _logger.LogInformation("Users retrieved and mapped successfully.");
                return mappedUsers;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while trying to get user by email, \nException: {ex.InnerException.Message}");
                return Enumerable.Empty<UserDto>(); ;
            }


        }

        public async Task<UserDto> GetUserByIdAsync(int id)
        {
            UserDto userResponse = new UserDto();
            try
            {
                
                _logger.LogInformation($"Fetching user with ID: {id}");
                var user = _userRepository.GetUserByIdAsync(id);
                if (user == null)
                {
                    _logger.LogInformation($"User with ID: {id} not found.");
                    return userResponse;
                }
                var mappedUser = _mapper.Map<UserDto>(user);
                if (mappedUser == null)
                {
                    _logger.LogInformation($"Mapping resulted in no user for ID: {id}.");
                    return userResponse;
                }
                _logger.LogInformation($"User with ID: {id} retrieved and mapped successfully.");

                return mappedUser;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while trying to get user by ID, \nException: {ex.InnerException.Message}");
                return userResponse;
            }
            
        }

        public async Task<IEnumerable<UserDto>> GetUserByNameAsync(string name)
        {
            try
            {
                var users = await _userRepository.GetUserByNameAsync(name);
                if (users == null || !users.Any())
                {
                    _logger.LogInformation("No users found.");
                    return Enumerable.Empty<UserDto>();
                }
                var mappedUsers = _mapper.Map<IEnumerable<UserDto>>(users);
                if (mappedUsers == null || !mappedUsers.Any())
                {
                    _logger.LogInformation("Mapping resulted in no users.");
                    return Enumerable.Empty<UserDto>();
                }
                _logger.LogInformation("Users retrieved and mapped successfully.");
                return mappedUsers;

            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while trying to get user by name, \nException: {ex.InnerException.Message}");
                return Enumerable.Empty<UserDto>(); ;
            }
           
        }

        public async Task<IEnumerable<UserDto>> GetUserByPhoneAsync(string phoneNumber)
        {

            try
            {
                var users = await _userRepository.GetUserByPhoneAsync(phoneNumber);
                if (users == null || !users.Any())
                {
                    _logger.LogInformation("No users found.");
                    return Enumerable.Empty<UserDto>();
                }
                var mappedUsers = _mapper.Map<IEnumerable<UserDto>>(users);
                if (mappedUsers == null || !mappedUsers.Any())
                {
                    _logger.LogInformation("Mapping resulted in no users.");
                    return Enumerable.Empty<UserDto>();
                }
                _logger.LogInformation("Users retrieved and mapped successfully.");
                return mappedUsers;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while trying to get user by phone number, \nException: {ex.InnerException.Message}");
                return Enumerable.Empty<UserDto>(); ;
            }
            
        }
    }
}
