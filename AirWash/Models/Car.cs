using System.ComponentModel.DataAnnotations;

namespace AirWash.Models
{
    public class Car
    {
        [Key]
        public int CarId { get; set; }   // PK
        public string RegistrationNumber { get; set; }
        public string Make { get; set; }
        public string Model { get; set; }

        // Foreign Key
        public int UserId { get; set; }
        public User User { get; set; }
    }
}
