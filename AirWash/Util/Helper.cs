using AirWash.DTOs;
using AirWash.Models;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AirWash.Util
{
    public class Helper : Profile
    {
        public Helper()
        {
            //Mapping configurations
            CreateMap<User, UserDto>().ReverseMap();
            CreateMap<UserDto, User>().ReverseMap();
            CreateMap<Car, CarDto>().ReverseMap();
            CreateMap<CarDto, Car>().ReverseMap();
            CreateMap<Booking, BookingDto>().ReverseMap();
            CreateMap<BookingDto, Booking>().ReverseMap();
            CreateMap<ComplexTable, ComplexTableDto>().ReverseMap();
            CreateMap<ComplexTableDto, ComplexTable>().ReverseMap();
            // Car wash service
            CreateMap<CarWashServiceDto, CarWashService>().ReverseMap();

            // Car wash location
            CreateMap<CarWashLocationDto, CarWashLocation>().ReverseMap();

            // Payment
            CreateMap<Payment, PaymentDto>().ReverseMap();


            // Car wash service
            CreateMap<CarWashService, CarWashServiceDto>().ReverseMap();

            // Car wash location
            CreateMap<CarWashLocation, CarWashLocationDto>().ReverseMap();

            // Payment
            CreateMap<PaymentDto, Payment>();




        }

        private static string Normalize(string value)
        {
            return value?.Trim().ToLowerInvariant();
        }



        public double CalculateServicePrice(string carType, string serviceType)
        {
            carType = Normalize(carType);
            serviceType = Normalize(serviceType);

            return (carType, serviceType) switch
            {
                ("hatchback", "basic") => 80.0,
                ("hatchback", "premium") => 120.0,
                ("hatchback", "full") => 180.0,

                ("sedan", "basic") => 100.0,
                ("sedan", "premium") => 150.0,
                ("sedan", "full") => 220.0,

                ("suv", "basic") => 130.0,
                ("suv", "premium") => 180.0,
                ("suv", "full") => 260.0,

                ("bakkie", "basic") => 150.0,
                ("bakkie", "premium") => 200.0,
                ("bakkie", "full") => 300.0,

                ("van", "basic") => 180.0,
                ("van", "premium") => 230.0,
                ("van", "full") => 350.0,

                _ => throw new ArgumentException(
                    $"Unsupported combination: carType='{carType}', serviceType='{serviceType}'")
            };
        }



    }
}
