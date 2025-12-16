using System.ComponentModel.DataAnnotations;

namespace AirWash.Models
{
    public class CarWashService
    {
        [Key]
        public int CarWashServiceId { get; set; }   // PK
        public string ServiceName { get; set; }
        public decimal Price { get; set; }
        public int DurationMinutes { get; set; }

        public ICollection<Booking> Bookings { get; set; }
    }
}
