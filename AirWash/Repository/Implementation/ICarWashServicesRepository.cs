using AirWash.Models;

namespace AirWash.Repository.Implmentation
{
    public interface ICarWashServicesRepository
    {
        Task<CarWashService> CreateCarWashServiceAsync(CarWashService carWashService);

        Task<List<CarWashService>> GetAllCarWashServicesAsync();
        Task<CarWashService> GetCarWashServicesByServiceNameAndCarTypeAsync(string serviceName, string carType);
        Task<bool> DeleteCarWashServiceAsync(int id);
        Task<CarWashService> UpdateCarWashService(CarWashService carWashService);
    }
}
