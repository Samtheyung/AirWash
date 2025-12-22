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
        }

    }
}
