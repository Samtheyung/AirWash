using System.ComponentModel.DataAnnotations;

namespace AirWash.Models
{
    public class CarWashLocation
    {
        [Key]
        public int CarWashLocationId { get; set; }   // PK
        public string Name { get; set; }
        public string Address { get; set; }

        public ICollection<Booking> Bookings { get; set; }
    }
}
