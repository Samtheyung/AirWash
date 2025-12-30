using AirWash.Models;
using AirWash.Repository.Implementation;

namespace AirWash.Repository
{
    public class CarWashLocationRepository : ICarWashLocationRepository
    {
        private readonly CarWashDbContext _context;
        private readonly ILogger<CarWashLocationRepository> _logger;

        public CarWashLocationRepository(CarWashDbContext context, ILogger<CarWashLocationRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<CarWashLocation> createCarWashLocationAsync(CarWashLocation carWashLocation)
        {
            

            var createWashLocation = _context.CarWashLocations.Add(carWashLocation);
            if (createWashLocation == null)
            {
                _logger.LogError("Failed to add Car Wash Location to the database context.");
                return null;
            }
            if (await _context.SaveChangesAsync() <= 0)
            {
                _logger.LogError("Failed to save Car Wash Location to the database.");
                return null;
            }
            return carWashLocation;
            //await _context.SaveChangesAsync();
        }
    }
}
