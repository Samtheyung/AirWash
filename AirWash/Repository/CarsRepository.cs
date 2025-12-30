using AirWash.Models;
using AirWash.Repository.Implmentation;

namespace AirWash.Repository
{
    public class CarsRepository : ICarRepository
    {
        private readonly ILogger<CarsRepository> _logger;
        private readonly CarWashDbContext _dbContext;
        public CarsRepository(CarWashDbContext dbContext, ILogger<CarsRepository> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<List<Car>> CreateCarAsync(Car car)
        {
            var response = new List<Car>();
            _logger.LogInformation("Creating a new car record.");
            var addCar = await _dbContext.Cars.AddAsync(car);
            if (addCar == null)
            {
                _logger.LogError("Failed to add car record to the database context.");
                return null;
            }
            var saveCar = await _dbContext.SaveChangesAsync();
            if (saveCar <= 0)
            {
                _logger.LogError("Failed to save car record to the database.");
                return null;
            }
            _logger.LogInformation("Car record created successfully.");
            
            response.Add(car);
            return response;
        }
    }
}
