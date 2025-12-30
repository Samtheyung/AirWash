using AirWash.DTOs;
using AirWash.Models;

namespace AirWash.Services.Implmentation
{
    public interface ICarWashServices
    {
        Task<CarWashServiceDto> createCarWashLocationAsync(CarWashServiceDto carWashService);
        Task<IEnumerable<CarWashServiceDto>> GetAllCarWashServicesAsync();

        Task<IEnumerable<CarWashServiceDto>> GetCarWashServicesByServiceNameAsync(string serviceName);

        Task<bool> DeleteCarWashServiceAsync(int id);
        Task<CarWashServiceDto> GetCarWashServiceByIdAsync(int id);
    }
}
