using AirWash.DTOs;
using AirWash.Models;
using AirWash.Repository.Implmentation;
using AirWash.Services.Implmentation;
using AirWash.Util;
using AutoMapper;

namespace AirWash.Services
{
    public class CarWashServices : ICarWashServices
    {
        private readonly ILogger<CarWashServices> _logger;
        private readonly IMapper _mapper;
        private readonly ICarWashServicesRepository _carWashServiceRepository;
        private readonly Helper _helper = new Helper();
        public CarWashServices(ILogger<CarWashServices> logger, IMapper mapper, ICarWashServicesRepository carWashServiceRepository)
        {
            _logger = logger;
            _mapper = mapper;
            _carWashServiceRepository = carWashServiceRepository;
        }
        public async Task<CarWashServiceDto> createCarWashLocationAsync(CarWashServiceDto carWashService)
        {
            CarWashServiceDto carWashServiceResponse = new CarWashServiceDto();
            try
            {
                
                var mappedCarWashService = _mapper.Map<CarWashService>(carWashService);
                if (mappedCarWashService == null)
                {
                    _logger.LogError("Failed to map Car Wash Service DTO to Car Wash Service entity.");
                    carWashServiceResponse.isSuccess = false;
                    carWashServiceResponse.responseMessage = "Mapping Error";
                    return carWashServiceResponse;
                }

                if (string.IsNullOrEmpty(mappedCarWashService.ServiceName) && string.IsNullOrEmpty(mappedCarWashService.CarType))
                {
                    _logger.LogError("Service Name and Car Type cannot be null or empty.");
                    carWashServiceResponse.isSuccess = false;
                    carWashServiceResponse.responseMessage = "Service Name and Car Type are required.";
                    return carWashServiceResponse;
                }

                try
                {
                    mappedCarWashService.Price = _helper.CalculateServicePrice(mappedCarWashService.ServiceName, mappedCarWashService.CarType);

                    var createdService = await _carWashServiceRepository.createCarWashServiceAsync(mappedCarWashService);
                    if (createdService == null)
                    {
                        _logger.LogError("Failed to create Car Wash Service in the repository layer");
                        carWashServiceResponse.isSuccess = false;
                        carWashServiceResponse.responseMessage = "Repository Error: Failed to create Car Wash Service in the repository layer";
                        return carWashServiceResponse;
                    }
                    var carWashServiceDto = _mapper.Map<CarWashServiceDto>(createdService);
                    carWashServiceDto.isSuccess = true;
                    carWashServiceDto.responseMessage = "Car Wash Service created successfully.";
                    return carWashServiceDto;
                }
                catch(Exception ex)
                {
                    _logger.LogError($"An error while trying to set price for this booking: {ex.Message}");
                    carWashServiceResponse.isSuccess = false;
                    carWashServiceResponse.responseMessage= $"Failed to set price for Car.\nException:{ex.InnerException.Message}";
                    return carWashServiceResponse;
                }
                
            }
            catch (Exception ex)
            {
                _logger.LogError($"An error occurred while mapping Car Wash Service dto to car wash service table: {ex.InnerException.Message}");
                carWashServiceResponse.responseMessage = $"Mapping Error. Exception: {ex.InnerException.Message}";
                carWashServiceResponse.isSuccess = false;
                return carWashServiceResponse;
            }
        }

        public Task<bool> DeleteCarWashServiceAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<CarWashServiceDto>> GetAllCarWashServicesAsync()
        {
            throw new NotImplementedException();
        }

        public Task<CarWashServiceDto> GetCarWashServiceByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<CarWashServiceDto>> GetCarWashServicesByServiceNameAsync(string serviceName)
        {
            throw new NotImplementedException();
        }
    }
}
