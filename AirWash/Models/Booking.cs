using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AirWash.Models
{
    public class Booking
    {
        [Key]
        public int BookingId { get; set; }   // PK
        public DateTime BookingDate { get; set; }
        public string TimeSlot { get; set; }
        public string Status { get; set; }

        // Foreign Keys

        [ForeignKey("UserId")]
        public int UserId { get; set; }

        [ForeignKey("CarId")]
        public int CarId { get; set; }

        [ForeignKey("CarWashServiceId")]
        public int CarWashServiceId { get; set; }

        [ForeignKey("CarWashLocationId")]
        public int CarWashLocationId { get; set; }

        // Navigation properties
        public User User { get; set; }
        public Car Car { get; set; }
        public CarWashService CarWashService { get; set; }
        public CarWashLocation CarWashLocation { get; set; }
        public Payment Payment { get; set; }
    }
}
