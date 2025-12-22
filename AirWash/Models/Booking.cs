using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AirWash.Models
{
    public class Booking
    {
        public Booking()
        {
            Car = new List<Car>();
            //User = new List<User>();
            //CarWashService = new List<CarWashService>();
            //CarWashLocation = new List<CarWashLocation>();
            //Payment = new List<Payment>();

        }


        [Key]
        public int BookingId { get; set; }   // PK
        public DateTime BookingDate { get; set; }
        public string TimeSlot { get; set; }
        public string Status { get; set; }

        // Foreign Keys

        //public int UserId { get; set; }
        //public int CarId { get; set; }
        //public int CarWashServiceId { get; set; }
        //public int CarWashLocationId { get; set; }
        //public int PaymentId { get; set; }

        // Navigation properties
        //[ForeignKey(nameof(UserId))]
        public User Users { get; }


        //[ForeignKey(nameof(CarId))]
        public List<Car> Car { get; set; }

        //[ForeignKey(nameof(CarWashServiceId))]
        public CarWashService CarWashService { get; set; }


        //[ForeignKey(nameof(CarWashLocationId))]
        public CarWashLocation CarWashLocation { get; set; }


        //[ForeignKey(nameof(PaymentId))]
        public Payment Payment { get; set; }

    }
}
