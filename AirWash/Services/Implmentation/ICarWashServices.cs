using AirWash.DTOs;
using AirWash.Models;

namespace AirWash.Services.Implmentation
{
    public interface ICarWashServices
    {
        Task<CarWashServiceDto> CreateCarWashServiceAsync(CarWashServiceDto carWashService);
        Task<List<CarWashServiceDto>> GetAllCarWashServicesAsync();

        Task<CarWashServiceDto> GetCarWashServicesByServiceNameAndCarTypeAsync(string serviceName, string carType);

        Task<bool> DeleteCarWashServiceAsync(int id);
        Task<CarWashServiceDto> GetCarWashServiceByIdAsync(int id);
    }
}
