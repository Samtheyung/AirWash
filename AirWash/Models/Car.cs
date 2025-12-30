using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AirWash.Models
{
    public class Car
    {

        public Car()
        {
            //User = new List<User>();
        }
        [Key]
        public int CarId { get; set; }   // PK
        public string RegistrationNumber { get; set; }
        public string Make { get; set; }
        public string Model { get; set; }
        public string Color { get; set; }
        public int Year { get; set; }

        // Foreign Key
        public int BookingId { get; set; }

        public int CarWashLocationId { get; set; }
        public int CarWashServiceId { get; set; }
        public Booking Booking { get; set; }

        public CarWashLocation CarWashLocation { get; set; }
        public CarWashService CarWashService { get; set; }

        //public int UserId { get; set; }

        //[ForeignKey(nameof(UserId))]
        //public User User { get; set; }
    }
}
