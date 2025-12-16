using System.ComponentModel.DataAnnotations;

namespace AirWash.Models
{
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }   // PK
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
        public string PaymentStatus { get; set; }
        public DateTime PaymentDate { get; set; }

        // Foreign Key (One-to-One)
        public int BookingId { get; set; }
        public Booking Booking { get; set; }
    }
}
