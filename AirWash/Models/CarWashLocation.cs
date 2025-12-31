using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AirWash.Models
{
    public class CarWashLocation
    {
        public CarWashLocation()
        {
           // Bookings = new List<Booking>();
        }
        [Key]
        public int CarWashLocationId { get; set; }   // PK
        public string Name { get; set; }
        public string Address { get; set; }
        public string unitNumber { get; set; }

        public string blockNumber { get; set; }
        public string companyName { get; set; }

        public ComplexTable Complex {  get; set; }
        public int ComplexId { get; set; }

        //public int BookingId { get; set; }

        //[ForeignKey(nameof(BookingId))]
        //public Booking Bookings { get; set; }
    }
}
