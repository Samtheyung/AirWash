using AirWash.DTOs;
using AirWash.Models;
using AirWash.Responses;

namespace AirWash.Repository.Implementation
{
    public interface IBookingRepository
    {
        Task<Booking> GetBookingByIdAsync(int id);
        Task<Booking> CreateBookingAsync(Booking booking);
    }
}
