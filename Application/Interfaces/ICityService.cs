using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces;

public interface ICityService
{
    Task<PagedResponse<CityDto>> GetAllAsync(int pageNumber, int pageSize);
    Task<CityDto?> GetByIdAsync(int id);
    Task<PagedResponse<CityDto>> GetCitiesOfCountryAsync(int countryId, int pageNumber, int pageSize);
    Task<bool> AddAsync(AddCityDto dto);
    Task<bool> UpdateAsync(int id, UpdateCityDto dto);
    Task<bool> DeleteAsync(int id);
}
