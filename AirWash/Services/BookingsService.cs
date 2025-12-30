using AirWash.DTOs;
//using AirWash.Implmentation;
using AirWash.Models;
using AirWash.Models.Requests;
using AirWash.Repository;
using AirWash.Repository.Implementation;
using AirWash.Repository.Implmentation;
using AirWash.Responses;
using AirWash.Services.Implmentation;
using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;

namespace AirWash.Services
{
    public class BookingsService : IBookingService
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IUsersRepository _userService;
        private readonly IMapper _mapper;
        private readonly ILogger<BookingsService> _logger;
        //private readonly CarWashDbContext _dbContext;
        private readonly ICarService _carService;

        public BookingsService(IBookingRepository bookingRepository, ICarService carService, IUsersRepository userService, IMapper mapper, ILogger<BookingsService> logger)
        {
            _bookingRepository = bookingRepository;
            _mapper = mapper;
            _logger = logger;
            _carService = carService;
            _userService = userService;


        }

        public async Task<CreateBookingResponse> CreateBookingAsync(CreateBookingRequest createBookingRequest)
        {
            CreateBookingResponse bookingResponse = new CreateBookingResponse();

            #region Step 1: Create User
            try
            {
                var mappedUser = _mapper.Map<User>(createBookingRequest.user);
                var createUser = await _userService.CreateUserAsync(mappedUser);
                if (createUser == null)
                {
                    bookingResponse.isSuccess = false;
                    bookingResponse.responseMessage = "Failed to create associated user for the booking.";
                    _logger.LogError("Failed to create associated user for the booking.");
                    return bookingResponse;
                }
                var mappedUserToBook = _mapper.Map<UserDto>(createUser);

                bookingResponse.user = mappedUserToBook;

                #endregion

                #region Step 2: Create booking

                try
                {
                    createBookingRequest.user = mappedUserToBook; //Assign the created UserId to the Booking's UserId

                    if (createBookingRequest.booking == null)
                    {
                        bookingResponse.isSuccess = false;
                        bookingResponse.responseMessage = "Booking Object is null";
                        _logger.LogError("Booking object is null");
                        return bookingResponse;
                    }

                    var mappedBooking = _mapper.Map<Booking>(createBookingRequest.booking);
                    mappedBooking.UserId = createUser.UserId;

                    //createBookingRequest.booking = createUser; //Assign the created UserId to the Booking's UserId

                    if (mappedBooking == null)
                    {
                        bookingResponse.isSuccess = false;
                        bookingResponse.responseMessage = "Failed to map UserDto to User Table";
                        _logger.LogError("Failed to map UserDto to User DB Table.");
                        return bookingResponse;
                    }
                    var createBooking = await _bookingRepository.CreateBookingAsync(mappedBooking);
                    if (createBooking == null)
                    {
                        bookingResponse.isSuccess = false;
                        bookingResponse.responseMessage = "Failed to create booking, booking service returned null";
                        _logger.LogError("Booking repository returned null response object");
                        return bookingResponse;
                    }
                     var mappedBookingDto = _mapper.Map<BookingDto>(createBooking);


                    bookingResponse.booking = mappedBookingDto;
                    bookingResponse.user = mappedUserToBook;
                    bookingResponse.booking.Car = createBookingRequest.booking.Car; // Temporarily assign cars from request, will be updated after car creation

                    // return createBooking;



                    #region Step 3: Create Car(s)

                    //Step 3: Create Car(s)

                    try
                    {
                        List<CarDto> carsToCreate = new List<CarDto>();
                        carsToCreate = bookingResponse.booking.Car;
                        var mappedCars = _mapper.Map<List<Car>>(bookingResponse.booking.Car);


                        //if (mappedCars == null || !mappedCars.Any())
                        //{
                        //    bookingResponse.isSuccess = true;
                        //    bookingResponse.responseMessage = "Booking and User created successfully. No cars to create.";
                        //    return bookingResponse;
                        //}
                        //foreach (var car in mappedCars)
                        //{
                        //    //car.UserId = createUser.UserId;
                            
                        //    car.BookingId = createBooking.BookingId;


                            
                        //    //carsToCreate.Add(car);
                        //}

                        var mappedCarsForCreation = _mapper.Map<List<CarDto>>(mappedCars);
                        var createCarsResponse = await _carService.CreatedCarAsync(mappedCarsForCreation, createBooking);
                        if (createCarsResponse == null)
                        {
                            bookingResponse.isSuccess = false;
                            bookingResponse.responseMessage = "Failed to create associated car(s) for the booking.";
                            _logger.LogError("Failed to create associated car(s) for the booking.");
                            return bookingResponse;
                        }
                        foreach (var createdCar in createCarsResponse)
                        {
                            if (!createdCar.isSuccess)
                            {
                                bookingResponse.isSuccess = createdCar.isSuccess;
                                bookingResponse.responseMessage = $"Failed to create car(s)\nError from car service: {createdCar.responseMessage}";
                                _logger.LogError("Failed to create associated car(s) for the booking.");
                                return bookingResponse;
                            }
                            bookingResponse.booking.Car = createCarsResponse;
                        }
                        

                        bookingResponse.isSuccess = true;
                        bookingResponse.responseMessage = "Booking, User, and Car(s) created successfully.";
                        return bookingResponse;



                    }
                    catch (Exception ex)
                    {
                        bookingResponse.isSuccess = false;
                        bookingResponse.responseMessage = "An error occurred while creating associated car(s) for the booking.";
                        _logger.LogError($"Exception in creating car(s): {ex.Message}");
                        return bookingResponse;
                    }

                    #endregion



                }
                catch (Exception ex)
                {
                    bookingResponse.isSuccess = false;
                    bookingResponse.responseMessage = "An error occurred while processing the booking.";
                    _logger.LogError($"Exception in CreateBookingAsync: {ex.Message}");
                    return bookingResponse;
                }
                #endregion



            }
            catch (Exception ex)
            {
                bookingResponse.isSuccess = false;
                // Log the exception
                return bookingResponse;
            }

        }

        public Task<bool> DeleteBookingAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<BookingDto>> GetAllBookingsAsync()
        {
            throw new NotImplementedException();
        }

        public Task<BookingDto> GetBookingByIdAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
