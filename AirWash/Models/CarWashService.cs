using AirWash.DTOs;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AirWash.Models
{
    public class CarWashService
    {

        public CarWashService()
        {
            //Bookings = new List<Booking>();
        }
        [Key]
        public int CarWashServiceId { get; set; }   // PK
        public string ServiceName { get; set; }
        public double Price { get; set; }
        public int DurationMinutes { get; set; }

        public string CarType { get; set; }

        //public int BookingId { get; set; }


        //public int BookingId { get; set; }

        //[ForeignKey(nameof(BookingId))]
        //public Booking Bookings { get; set; }
    }
}
