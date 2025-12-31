namespace AirWash.DTOs
{
    public class CarWashServiceDto
    {
        public CarWashServiceDto()
        {
            //Bookings = new List<BookingDto>();
        }
        public string ServiceName { get; set; }
        public double Price { get; set; }
        public int DurationMinutes { get; set; }

        public string CarType { get; set; }
        public bool isSuccess { get; set; }
        public string responseMessage { get; set; }
        

        // public BookingDto Bookings { get; set; }
    }
}
