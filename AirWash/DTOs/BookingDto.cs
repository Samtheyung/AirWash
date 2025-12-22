using AirWash.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace AirWash.DTOs
{
    public class BookingDto
    {
        public BookingDto()
        {
           // User = new List<UserDto>();
           // Car = new List<CarDto>();
            CarWashService = new List<CarWashServiceDto>();
            CarWashLocation = new List<CarWashLocationDto>();
            Payment = new List<PaymentDto>();

        }
        public DateTime BookingDate { get; set; }
        public string TimeSlot { get; set; }
        public string Status { get; set; }
        public bool isSuccess { get; set; }

        // Navigation properties
        //public ICollection<UserDto> User { get; set; }
       // public ICollection<CarDto> Car { get; set; }
        public ICollection<CarWashServiceDto> CarWashService { get; set; }
        public ICollection<CarWashLocationDto> CarWashLocation { get; set; }
        public ICollection<PaymentDto> Payment { get; set; }
    }
}
