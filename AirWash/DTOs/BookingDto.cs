using AirWash.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace AirWash.DTOs
{
    public class BookingDto
    {
        public BookingDto()
        {
            Car = new List<CarDto>();
            //CarWashService = new CarWashServiceDto();
            //CarWashLocation = new CarWashLocationDto();
            Payment = new PaymentDto();


        }
        public DateTime BookingDate { get; set; }
        public string TimeSlot { get; set; }
        public string Status { get; set; }
        public bool isSuccess { get; set; }
        public string responseMessage { get; set; }

        // Navigation properties
        //public UserDto User { get; set; }
        public List<CarDto> Car { get; set; }
        //public CarWashServiceDto CarWashService { get; set; }
        //public CarWashLocationDto CarWashLocation { get; set; }
        public PaymentDto Payment { get; set; }
    }
}
