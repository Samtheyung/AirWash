using AirWash.Models;

namespace AirWash.Services.Implmentation
{
    public interface IBookings
    {
        Task<IEnumerable<Booking>> GetAllBookingsAsync();
        Task<Booking?> GetBookingByIdAsync(int id);
        Task<Booking> CreateBookingAsync(Booking booking);
        Task<bool> DeleteBookingAsync(int id);
    }
}
