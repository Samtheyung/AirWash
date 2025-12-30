using AirWash.DTOs;
using AirWash.Models;

namespace AirWash.Services.Implmentation
{
    public interface ICarService
    {
        Task<IEnumerable<CarDto>> GetAllPaymentsAsync();
        Task<List<CarDto>> CreatedCarAsync(List<CarDto> car, Booking bookingId);
        Task<Car> CreatePaymentAsync(Payment payment);
        Task<bool> DeletePaymentAsync(int id);
    }
}
