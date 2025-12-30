using AirWash.Models;

namespace AirWash.Repository.Implmentation
{
    public interface ICarRepository
    {
        Task<List<Car>> CreateCarAsync(Car car);
    }
}
