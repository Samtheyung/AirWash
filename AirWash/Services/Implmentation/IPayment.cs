using AirWash.Models;

namespace AirWash.Services.Implmentation
{
    public interface IPayment
    {
        Task<IEnumerable<Payment>> GetAllPaymentsAsync();
        Task<Payment?> GetPaymentByIdAsync(int id);
        Task<Payment> CreatePaymentAsync(Payment payment);
        Task<bool> DeletePaymentAsync(int id);
    }
}
