using System.ComponentModel.DataAnnotations;

namespace AirWash.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }   // PK
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        // Navigation properties
        public ICollection<Car> Cars { get; set; }
        public ICollection<Booking> Bookings { get; set; }
    }
}
