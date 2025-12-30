using AirWash.Models;

namespace AirWash.Repository.Implmentation
{
    public interface ICarWashServicesRepository
    {
        Task<CarWashService> createCarWashServiceAsync(CarWashService carWashService);

        Task<IEnumerable<CarWashService>> GetAllCarWashServicesAsync();
        Task<IEnumerable<CarWashService>> GetCarWashServicesByServiceNameAsync(string serviceName);
        Task<bool> DeleteCarWashServiceAsync(int id);
    }
}
