using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AirWash.Models
{
    public class Payment
    {

        public Payment()
        {
            //Booking = new List<Booking>();
        }
        [Key]
        public int PaymentId { get; set; }   // PK
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
        public string PaymentStatus { get; set; }
        public DateTime PaymentDate { get; set; }

        // Foreign Key (One-to-One)
        //public int BookingId { get; set; }

        //[ForeignKey(nameof(BookingId))]
        //public Booking Booking { get; set; }

   

  
    }
}
