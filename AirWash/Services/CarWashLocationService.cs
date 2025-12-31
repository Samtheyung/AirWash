using AirWash.DTOs;
using AirWash.Models;
using AirWash.Repository.Implementation;
using AirWash.Services.Implmentation;
using AutoMapper;
using System.Runtime.InteropServices;

namespace AirWash.Services
{
    public class CarWashLocationService : ICarWashLocationService
    {
        private readonly ILogger<CarWashLocationService> _logger;
        private readonly ICarWashLocationRepository _carWashLocationRepository;
        private readonly ComplexService _complexService;
        private readonly IMapper _mapper;

        public CarWashLocationService()
        {
            
        }
        public CarWashLocationService(ICarWashLocationRepository carWashLocationRepository, IMapper mapper, ILogger<CarWashLocationService> logger, ComplexService complexService)
        {
            _carWashLocationRepository = carWashLocationRepository;
            _logger = logger;
            _complexService = complexService;
            _mapper = mapper;
        }
        public async Task<CarWashLocationDto> CreateCarWashLoactionAsync(CarWashLocationDto carWashLocation)
        {
            CarWashLocationDto carWashloactionResponse = new CarWashLocationDto();


            try
            {
                //Step 1 Create new Complex 
                var locationComplex = await _complexService.CreateComplexAsync(carWashLocation.Complex);

                if (locationComplex == null)
                {
                    _logger.LogError("Failed to create Complex for Car Wash Location.");
                    carWashloactionResponse.responseMessage = "Failed to create Complex for Car Wash Location.";
                    carWashloactionResponse.isSuccess = false;
                    return carWashloactionResponse;
                }
                if (!locationComplex.isSuccess)
                {
                    _logger.LogError($"Failed to create Complex for Car Wash Location.\nError From Carwash Location Service: {locationComplex.responseMessage}");
                    carWashloactionResponse.responseMessage = $"{locationComplex.responseMessage}";
                    carWashloactionResponse.isSuccess = false;
                    return carWashloactionResponse;
                }
                //var locationComplexMapped = _mapper.Map<ComplexTable>(locationComplex);
                //Step 2 Create Car Wash Location with the created Complex Id
                carWashLocation.Complex = locationComplex;

                try
                {
                    _logger.LogInformation("Mapping CarWashLocationDto to CarWashLocation model.");
                    var mappedCarWashLocation = _mapper.Map<CarWashLocation>(carWashLocation); 
                    var mappedComplex = _mapper.Map<ComplexTable>(locationComplex);
                    _logger.LogInformation("CarWashLocationDto mapped successfully, Creating Car Wash Location in the repository.");

                    //set the ComplexId for the Car Wash Location
                    mappedCarWashLocation.ComplexId = mappedComplex.Id;


                    var createCarWashLocation = await _carWashLocationRepository.createCarWashLocationAsync(mappedCarWashLocation);

                    if(createCarWashLocation == null)
                    {
                        _logger.LogError("Failed to create Car Wash Location in the database.");
                        carWashloactionResponse.isSuccess = false;
                        carWashloactionResponse.responseMessage = "Failed to create Car Wash Location in the database.";
                        return carWashloactionResponse;
                    }
                    var mappedCarWashLocationDto = _mapper.Map<CarWashLocationDto>(createCarWashLocation);
                    mappedCarWashLocationDto.isSuccess = true;
                    mappedCarWashLocationDto.responseMessage = $"Car Wash Location created successfully. with ID: {createCarWashLocation.CarWashLocationId}";
                    return mappedCarWashLocationDto;


                }
                catch (Exception ex)
                {

                    _logger.LogError($"Error while trying to map ComplexTableDto to ComplexTable, \nException: {ex.InnerException.Message}");
                    carWashloactionResponse.responseMessage = $"Error while trying to create carwash location{carWashloactionResponse.responseMessage}";
                    return carWashloactionResponse;
                }


            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while trying to create car wash location, \nException: {ex.InnerException.Message}");
                carWashloactionResponse.isSuccess = false;
                carWashloactionResponse.responseMessage = $"Error while trying to create complex for car wash location, \nException: {ex.InnerException.Message}";
                return carWashloactionResponse;
            }

        }
    }
}
