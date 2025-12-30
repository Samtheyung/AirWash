using AirWash.Models;

namespace AirWash.Repository.Implementation
{
    public interface ICarWashLocationRepository
    {
        Task<CarWashLocation> createCarWashLocationAsync(CarWashLocation carWashLocation);
    }
}
