using AirWash.Models;

namespace AirWash.DTOs
{
    public class PaymentDto
    {
        public PaymentDto()
        {
           // Booking = new List<BookingDto>();
        }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
        public string PaymentStatus { get; set; }
        public DateTime PaymentDate { get; set; }
        public bool IsSuccess { get; set; }

        // Foreign Key (One-to-One)
        //public BookingDto Booking { get; set; }
    }
}
