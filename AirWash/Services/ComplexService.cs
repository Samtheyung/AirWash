using AirWash.DTOs;
using AirWash.Models;
using AirWash.Repository.Implementation;
using AirWash.Services.Implmentation;
using AutoMapper;

namespace AirWash.Services
{
    public class ComplexService : IComplexService
    {
        private readonly IMapper _mapper;
        private readonly ILogger<ComplexService> _logger;
        private readonly IComplexRepository _complexRepository;
        public ComplexService(IComplexRepository complexRepository, IMapper mapper, ILogger<ComplexService> logger)
        {
            _complexRepository = complexRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ComplexTableDto> CreateComplexAsync(ComplexTableDto complexTable)
        {
            
            try
            {
                var mappedComplexTable = _mapper.Map<ComplexTable>(complexTable);
                var createComplex = await _complexRepository.CreateComplex(mappedComplexTable);
                if(createComplex == null)
                {
                    _logger.LogError("Failed to create ComplexTable record in the database.");
                    return new ComplexTableDto
                    {
                        isSuccess = false,
                        responseMessage = "Failed to create ComplexTable record in the database."   
                    };
                }
                var mappedComplexTableDto = _mapper.Map<ComplexTableDto>(createComplex);
                mappedComplexTableDto.isSuccess = true;
                mappedComplexTableDto.responseMessage = "ComplexTable record created successfully.";
                return mappedComplexTableDto;

            }
            catch(Exception ex)
            {
                _logger.LogError($"An error occurred while mapping ComplexTableDto to ComplexTable: {ex.Message}");
                throw;
            }
            
        }

        public async Task<List<ComplexTableDto>> GetAllComplexesAsync()
        {
            try
            {
                var complexTables = await _complexRepository.GetAllComplexes();
                if(complexTables == null || !complexTables.Any())
                {
                    _logger.LogWarning("No ComplexTable records found in the database.");
                    return new List<ComplexTableDto>();
                }
                var mappedComplexTables = _mapper.Map<List<ComplexTableDto>>(complexTables);
                var mappedComplexTablesWithStatus = mappedComplexTables.Select(ct => 
                {
                    ct.isSuccess = true;
                    ct.responseMessage = "ComplexTable records retrieved successfully.";
                    return ct;
                }).ToList();
                return mappedComplexTables;
            }
            catch(Exception ex)
            {
                _logger.LogError($"An error occurred while retrieving ComplexTable records: {ex.Message}");
                throw;
            }
            
        }
    }
}
