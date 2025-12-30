using AirWash.DTOs;
using AirWash.Models;

namespace AirWash.Services.Implmentation
{
    public interface ICarWashLocationService
    {

        Task<CarWashLocationDto> CreateCarWashLoactionAsync(CarWashLocationDto carWashLocation);
    }
}
