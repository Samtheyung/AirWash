using AirWash.DTOs;
using AirWash.Repository;
using AirWash.Repository.Implmentation;
using AirWash.Services;
using AirWash.Services.Implmentation;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using Microsoft.Extensions.DependencyInjection;
using AutoMapper;
using AirWash.Util;
using AirWash.Repository.Implementation;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddAutoMapper(typeof(Helper));
//builder.Services.AddAutoMapper(config =>
//{
//    config.AddProfile<UserProfile>();
//});

builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<IUsers, UserService>();
//builder.Services.AddTransient<IBookingService, UserService>();
builder.Services.AddScoped<IUsersRepository, UserRepository>();

builder.Services.AddScoped<BookingsService>();
builder.Services.AddScoped<IBookingService, BookingsService>();
builder.Services.AddScoped<IBookingRepository, BookingsRepository>();

builder.Services.AddScoped<CarsService>();
builder.Services.AddScoped<ICarService, CarsService>();
builder.Services.AddScoped<ICarRepository, CarsRepository>();

builder.Services.AddScoped<ComplexService>();
builder.Services.AddScoped<IComplexService, ComplexService>();
builder.Services.AddScoped<IComplexRepository, ComplexRepository>();

builder.Services.AddScoped<CarWashLocationService>();
builder.Services.AddScoped<ICarWashLocationService, CarWashLocationService>();
builder.Services.AddScoped<ICarWashLocationRepository, CarWashLocationRepository>();


//builder.Services.AddTransient<ICarWashServices, CarWashServices>();
//builder.Services.AddTransient<ICarWashServicesRepository, CarWashServicesRepository>();
//builder.Services.AddTransient<ICars,CarsRepository>();

// Register DbContext and connect to SQL Server
builder.Services.AddDbContext<CarWashDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("CarWashDb")));


// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();


app.Run();
