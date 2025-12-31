using AirWash.Models;
using AirWash.Repository.Implmentation;

namespace AirWash.Repository
{
    public class CarWashServicesRepository : ICarWashServicesRepository
    {
        private readonly CarWashDbContext _context;
        private readonly ILogger<CarWashServicesRepository> _logger;
        public CarWashServicesRepository(CarWashDbContext context, ILogger<CarWashServicesRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<CarWashService> CreateCarWashServiceAsync(CarWashService carWashService)
        {
            var  createWashService =  _context.CarWashServices.Add(carWashService);

            if(createWashService == null)
            {
                _logger.LogError("Failed to add Car Wash Service to the database context.");
                return null;
            }

            if (await _context.SaveChangesAsync() <= 0)
            {
                _logger.LogError("Failed to save Car Wash Service to the database.");
                return null;
            }
            return carWashService;
            //await _context.SaveChangesAsync();
        }

        public async Task<List<CarWashService>> GetAllCarWashServicesAsync()
        {
            var carWashServices = _context.CarWashServices.ToList();
            if(carWashServices == null || carWashServices.Count == 0)
            {
                _logger.LogInformation("No Car Wash Services found in the database.");
                return null;
            }
            return carWashServices;
        }

        public async Task<CarWashService> getCarWashServiceById(int id)
        {
            var carWashService = await _context.CarWashServices.FindAsync(id);
            if(carWashService == null)
            {
                _logger.LogInformation($"Car Wash Service with ID: {id} not found.");
                return null;
            }
            return carWashService;
        }

        public async Task<CarWashService> GetCarWashServicesByServiceNameAndCarTypeAsync(string serviceName, string carType)
        {
            var carWashServices = _context.CarWashServices
                .Where(cws => cws.ServiceName.Contains(serviceName)).Where(cws => cws.CarType.Equals(carType))
                .FirstOrDefault();
            if (carWashServices == null)
            {
                _logger.LogInformation($"No Car Wash Services found with Service Name containing: {serviceName}.");
                return null;
            }
            return carWashServices;
        }

        public async Task<bool> DeleteCarWashServiceAsync(int id)
        {
            var carWashService = await _context.CarWashServices.FindAsync(id);
            if(carWashService == null)
            {
                _logger.LogInformation($"Car Wash Service with ID: {id} not found.");
                return false;
            }
            _context.CarWashServices.Remove(carWashService);
            if (await _context.SaveChangesAsync() <= 0)
            {
                _logger.LogError("Failed to delete Car Wash Service from the database.");
                return false;
            }
            return true;
        }

        public async Task<CarWashService> UpdateCarWashService(CarWashService carWashService)
        {
            var existingService = await _context.CarWashServices.FindAsync(carWashService.CarWashServiceId);
            if(existingService == null)
            {
                _logger.LogInformation($"Car Wash Service with ID: {carWashService.CarWashServiceId} not found.");
                return null;
            }
            existingService.ServiceName = carWashService.ServiceName;
            existingService.DurationMinutes = carWashService.DurationMinutes;
            existingService.CarType = carWashService.CarType;
            //existingService.Description = carWashService.Description;
            existingService.Price = carWashService.Price;
            _context.CarWashServices.Update(existingService);
            if (await _context.SaveChangesAsync() <= 0)
            {
                _logger.LogError("Failed to update Car Wash Service in the database.");
                return null;
            }
            return existingService;
        }

    }
}
