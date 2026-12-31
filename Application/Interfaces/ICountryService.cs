using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces;

public interface ICountryService
{
    Task<PagedResponse<CountryDto>> GetAllAsync(int pageNumber, int pageSize);
    Task<CountryDto?> GetByIdAsync(int id);
    Task AddAsync(AddCountryDto dto);
    Task<bool> UpdateAsync(int id, UpdateCountryDto dto);
    Task<bool> DeleteAsync(int id);
}
