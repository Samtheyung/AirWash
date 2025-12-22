using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AirWash.Models
{
    public class User
    {

        public User()
        {
            //Cars = new List<Car>();
            //Bookings = new List<Booking>();
        }
        [Key]
        public int UserId { get; set; }   // PK
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        //public int BookingId { get; set; }
        //public int CarId { get; set; }

        // Navigation properties

        //[ForeignKey(nameof(CarId))]
        //public Car Cars { get; set; }

        //[ForeignKey(nameof(BookingId))]
        //public Booking Bookings { get; set; }

        //[ForeignKey(nameof(CarId))]
        public ICollection<Car> Cars { get; set; } = new List<Car>();

        //[ForeignKey(nameof(BookingId))]
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
