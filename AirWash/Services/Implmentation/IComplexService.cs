using AirWash.DTOs;
using AirWash.Models;

namespace AirWash.Services.Implmentation
{
    public interface IComplexService
    {
        Task<ComplexTableDto> CreateComplexAsync(ComplexTableDto complexTable);
        Task<List<ComplexTableDto>> GetAllComplexesAsync();
    }
}
