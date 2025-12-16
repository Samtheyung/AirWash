using AirWash.Models;

namespace AirWash.Services.Implmentation
{
    public interface ICars
    {
        Task<IEnumerable<Car>> GetAllPaymentsAsync();
        Task<Car?> GetPaymentByIdAsync(int id);
        Task<Car> CreatePaymentAsync(Payment payment);
        Task<bool> DeletePaymentAsync(int id);
    }
}
