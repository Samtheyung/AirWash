using AirWash.Models;
using AirWash.Repository.Implementation;
using Microsoft.EntityFrameworkCore;

namespace AirWash.Repository
{
    public class ComplexRepository : IComplexRepository
    {
        private readonly CarWashDbContext _carWashDbContext;
        private readonly ILogger<ComplexRepository> _logger;

        public ComplexRepository(CarWashDbContext carWashDbContext, ILogger<ComplexRepository> logger)
        {
            _carWashDbContext = carWashDbContext;
            _logger = logger;
        }

        public async Task<ComplexTable> CreateComplex(ComplexTable complexTable)
        {
            var createComplex = _carWashDbContext.Add(complexTable);
            if (createComplex == null)
            {
                _logger.LogError("Failed to add ComplexTable to the database context.");
                return null;
            }
            if (await _carWashDbContext.SaveChangesAsync() <= 0)
            {
                _logger.LogError("Failed to save ComplexTable to the database.");
                return null;
            }


            return complexTable;
        }

        public async Task<List<ComplexTable>> GetAllComplexes()
        {
            return await _carWashDbContext.Set<ComplexTable>().ToListAsync();
        }
    }
}
