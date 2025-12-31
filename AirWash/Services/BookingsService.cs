using AirWash.DTOs;
//using AirWash.Implmentation;
using AirWash.Models;
using AirWash.Models.Requests;
using AirWash.Repository;
using AirWash.Repository.Implementation;
using AirWash.Repository.Implmentation;
using AirWash.Responses;
using AirWash.Services.Implmentation;
using AirWash.Util;
using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;

namespace AirWash.Services
{
    public class BookingsService : IBookingService
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IUsersRepository _userService;
        private readonly IMapper _mapper;
        private readonly Helper _helper = new Helper();
        private readonly ICarWashLocationService _carWashLocationService;
        private readonly ICarWashServices _carWashService;

        private readonly ILogger<BookingsService> _logger;
        //private readonly CarWashDbContext _dbContext;
        private readonly ICarService _carService;

        public BookingsService(IBookingRepository bookingRepository, ICarWashLocationService carWashLocationService, ICarService carService, IUsersRepository userService, IMapper mapper, ILogger<BookingsService> logger, ICarWashServices carWashService)
        {
            _bookingRepository = bookingRepository;
            _mapper = mapper;
            _logger = logger;
            _carService = carService;
            _userService = userService;
            _carWashLocationService = carWashLocationService;
            _carWashService = carWashService;
            //_helper = helper;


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

                    //Step  Create CarWash Service(s) for each car

                    var newCarList = new List<CarDto>();

                    try
                    {
                        
                        foreach(var carRequest in createBookingRequest.booking.Car)
                        {
                            //var mappedCarwashService = _mapper.Map<CarWashService>(carRequest.CarWashService);
                            //if (mappedCarwashService == null)
                            //{
                            //    bookingResponse.isSuccess = false;
                            //    bookingResponse.responseMessage = "Failed to map Car Wash Service DTO to Car Wash Service entity.";
                            //    _logger.LogError("Failed to map Car Wash Service DTO to Car Wash Service entity.");
                            //    return bookingResponse;
                            //}

                            //if (string.IsNullOrEmpty(mappedCarwashService.ServiceName) || string.IsNullOrEmpty(mappedCarwashService.CarType))
                            //{
                            //    bookingResponse.isSuccess = false;
                            //    bookingResponse.responseMessage = "Service Name or Car Type cannot be null or empty.";
                            //    _logger.LogError("Service Name and Car Type cannot be null or empty.");
                            //    return bookingResponse;
                            //}

                            //carRequest.CarWashService.Price = _helper.CalculateServicePrice(carRequest.CarWashService.CarType, carRequest.CarWashService.ServiceName);
                            

                            var createService = await _carWashService.CreateCarWashServiceAsync(carRequest.CarWashService);
                            if (createService == null)
                            {
                                bookingResponse.isSuccess = false;
                                bookingResponse.responseMessage = "Failed to create associated service(s) for the booking.";
                                _logger.LogError("Failed to create associated service(s) for the booking.");
                                return bookingResponse;
                            }

                            var mappedService = _mapper.Map<CarWashService>(createService);
                            carRequest.CarWashService = createService;

                            //Create Location
                            //var carWashLocation = _mapper.Map<CarWashLocation>(carRequest.CarWashLocation);
                            //mappedLocation.BookingId = createBooking.BookingId;
                            var createLocation = await _carWashLocationService.CreateCarWashLoactionAsync(carRequest.CarWashLocation);
                            if (createLocation == null)
                            {
                                bookingResponse.isSuccess = false;
                                bookingResponse.responseMessage = "Failed to create associated location for the booking.";
                                _logger.LogError("Failed to create associated location for the booking.");
                                return bookingResponse;
                            }
                            var mappedLocation = _mapper.Map<CarWashLocation>(createLocation);

                            carRequest.CarWashLocation = createLocation;
                            carRequest.CarWashLocation.Complex = createLocation.Complex;
                            //bookingResponse.booking.Car.Add(carLocationRequest);

                            newCarList.Add(new CarDto
                            {
                                CarWashLocation = createLocation,
                                CarWashService = createService,
                                Color = carRequest.Color,
                                RegistrationNumber = carRequest.RegistrationNumber,
                                Type = carRequest.Type,
                                Make = carRequest.Make,
                                Model = carRequest.Model,
                                isSuccess = carRequest.isSuccess,
                                responseMessage = $"Service with ID {mappedService.CarWashServiceId} created\nCar wash location at complex {mappedLocation.Complex.ComplexName} with ID {mappedLocation.ComplexId} created successfully",
                            });
                            //bookingResponse.booking.Car.Add(carRequest);
                            //carRequest.CarWashService = mappedServiceDto;

                            //bookingResponse.booking.Car.CarWashService = mappedServiceDto;
                        }

                        bookingResponse.booking.Car = newCarList;


                    }
                    catch(Exception ex)
                    {
                        bookingResponse.isSuccess = false;
                        bookingResponse.responseMessage = "An error occurred while creating associated service(s) for the booking.";
                        _logger.LogError($"Exception in creating service(s): {ex.Message}");
                        return bookingResponse;
                    }

                    


                    #region Step 3: Create Car(s)

                    //Step 3: Create Car(s)

                    try
                    {
                        //add location and service to booking response before creating cars

                        _logger.LogDebug("Add service and location to booking");
                        
                        
                        List<CarDto> carsToCreate = new List<CarDto>();
                        carsToCreate = newCarList;
                        var mappedCars = _mapper.Map<List<Car>>(newCarList);
                        //var mappedServiceDto = _mapper.Map<CarWashService>(bookingResponse.booking.CarWashService);
                        //var mappedLocationDto = _mapper.Map<CarWashLocation>(bookingResponse.booking.CarWashLocation);


                        var mappedCarsForCreation = _mapper.Map<List<CarDto>>(mappedCars);


                        var createCarsResponse = await _carService.CreatedCarAsync(newCarList, createBooking);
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
