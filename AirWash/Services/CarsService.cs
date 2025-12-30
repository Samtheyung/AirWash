using AirWash.DTOs;
using AirWash.Models;
using AirWash.Repository;
using AirWash.Repository.Implmentation;
using AirWash.Services.Implmentation;
using AutoMapper;

namespace AirWash.Services
{
    public class CarsService : ICarService
    {
        private readonly ILogger<CarsService> _logger;
        private readonly IMapper _mapper;


        private readonly ICarRepository _carRepository;
        public CarsService(ILogger<CarsService>logger, ICarRepository carRepository, IMapper mapper)
        {
            _logger = logger;
            _carRepository = carRepository;
            _mapper = mapper;
        }

        public async Task<List<CarDto>> CreatedCarAsync(List<CarDto> Car, Booking booking) 
        { 
            List<CarDto> carResponse = new List<CarDto>();
            try
            {
                //var mappedCar = _mapper.Map<Car>(Car);
                foreach (var singleCar in Car)
                {
                    //carResponse.Add(new CarDto());
                    var mappedCar = _mapper.Map<Car>(singleCar);
                    if (mappedCar == null)
                    {
                        carResponse[0].isSuccess = false;
                        carResponse[0].responseMessage = "Failed to map CarDto to Car Table";
                        _logger.LogError("Failed to map car to DB Table.");
                        return carResponse;
                    }
                    mappedCar.BookingId = booking.BookingId;

                    var createdCar = await _carRepository.CreateCarAsync(mappedCar);

                    var mappedResponse = _mapper.Map<List<CarDto>>(createdCar);

                    if (mappedResponse == null)
                    {
                        carResponse[0].isSuccess = false;
                        carResponse[0].responseMessage = "Failed to map Car Entity to CarDto";
                        _logger.LogError("Failed to map car to DB Table.");
                        return carResponse;
                    }

                    //carResponse = mappedResponse;

                    foreach (var car in mappedResponse)
                    {
                        car.isSuccess = true;

                        for(int i = 0; i < createdCar.Count; i++)
                        {
                            car.responseMessage = $"Car created successfully with car id: {createdCar[i].CarId} ";
                        }

                        carResponse.Add(car);

                    }

                }


                return carResponse;
            }
            catch (Exception ex)
            {
                carResponse[0].isSuccess = false;
                carResponse[0].responseMessage = $"An error occurred while creating the car: {ex.Message}";
                _logger.LogError(ex, "An error occurred while creating the car.");
                return carResponse;
            }
        }

        public Task<Car> CreatePaymentAsync(Payment payment)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeletePaymentAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<CarDto>> GetAllPaymentsAsync()
        {
            throw new NotImplementedException();
        }
    }
}
