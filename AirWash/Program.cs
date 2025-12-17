using AirWash.Repository;
using AirWash.Repository.Implmentation;
using AirWash.Services;
using AirWash.Services.Implmentation;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<IUsers, UserService>();
builder.Services.AddScoped<IUsersRepository, UserRepository>();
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
