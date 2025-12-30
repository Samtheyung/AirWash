using AirWash.Models;

namespace AirWash.Repository.Implementation
{
    public interface IComplexRepository
    {
        Task<ComplexTable> CreateComplex(ComplexTable complexTable);
        Task<List<ComplexTable>> GetAllComplexes();
    }
}
