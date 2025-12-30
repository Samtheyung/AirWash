using AirWash.DTOs;
using AirWash.Models;
using AirWash.Models.Requests;
using AirWash.Responses;

namespace AirWash.Services.Implmentation
{
    public interface IBookingService
    {
        Task<IEnumerable<BookingDto>> GetAllBookingsAsync();
        Task<BookingDto> GetBookingByIdAsync(int id);
        Task<CreateBookingResponse> CreateBookingAsync(CreateBookingRequest bookingRequest);
        Task<bool> DeleteBookingAsync(int id);
    }
}
