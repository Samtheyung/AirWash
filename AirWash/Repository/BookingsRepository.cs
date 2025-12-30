using AirWash.DTOs;
using AirWash.Models;
using AirWash.Repository.Implementation;
using AirWash.Repository.Implmentation;

//using AirWash.Repository.Implmentation;
using AirWash.Responses;
using AutoMapper;

namespace AirWash.Repository
{
    public class BookingsRepository : IBookingRepository
    {
        private readonly IMapper _mapper;
        private readonly ILogger<BookingsRepository> _logger;
        private readonly IUsersRepository _userRepository;
        private readonly ICarRepository _carRepository;
        private readonly CarWashDbContext _dbContext;

        public BookingsRepository(ILogger<BookingsRepository> logger, IUsersRepository userRepository, ICarRepository carRepository, CarWashDbContext dbContext)
        {
            _userRepository = userRepository;
            _logger = logger;
            _dbContext = dbContext;
            _carRepository = carRepository;
        }

        public async Task<Booking> GetBookingByIdAsync(int id)
        {
            _logger.LogInformation($"Fetching booking with ID: {id}");
            var booking = await _dbContext.Bookings.FindAsync(id);
            if (booking == null)
            {
                _logger.LogInformation($"Booking with ID: {id} not found.");
                return booking;
            }
            _logger.LogInformation($"Booking with ID: {id} retrieved successfully.");
            return booking;
        }

        public async Task<Booking>CreateBookingAsync(Booking booking)
        {
           


            _logger.LogInformation("Creating a new booking.");
            var addBooking = await _dbContext.Bookings.AddAsync(booking);
            if (addBooking == null) 
            {
                _logger.LogError("Failed to create booking.");
                return null;
            }
            var saveBooking = await _dbContext.SaveChangesAsync();
            if (saveBooking <= 0)
            {
                _logger.LogError("Failed to save booking to the database.");
                return null;
            }
            _logger.LogInformation("Booking created successfully.");
            return booking;


            //return bookingResponse;
        }
    }
}
