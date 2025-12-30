using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AirWash.Models
{
    public class Booking
    {
        public Booking()
        {
           // Car = new List<Car>();

        }


        [Key]
        public int BookingId { get; set; }   // PK
        public DateTime BookingDate { get; set; }
        public string TimeSlot { get; set; }
        public string Status { get; set; }
        public int UserId { get; set; }  // FK


        //[ForeignKey(nameof(CarId))]
        //public List<Car> Car { get; set; }

        ////[ForeignKey(nameof(CarWashServiceId))]
        //public CarWashService CarWashService { get; set; }


        ////[ForeignKey(nameof(CarWashLocationId))]
        //public CarWashLocation CarWashLocation { get; set; }


        ////[ForeignKey(nameof(PaymentId))]
        //public Payment Payment { get; set; }

    }
}
