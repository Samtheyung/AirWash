using AirWash.Models;

namespace AirWash.DTOs
{
    public class CarWashLocationDto
    {
        public CarWashLocationDto()
        {
           // Bookings = new List<BookingDto>();
        }
        public string Name { get; set; }
        public string Address { get; set; }
        public string ComplexName { get; set; }
        public string unitNumber { get; set; }

        public string blockNumber { get; set; }
        public string companyName { get; set; }

        public string responseMessage { get; set; }
        public bool isSuccess { get; set; }
        public ComplexTableDto Complex { get; set; }

        //public BookingDto Bookings { get; set; }
    }
}
