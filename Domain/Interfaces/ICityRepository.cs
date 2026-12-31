using Domain.Entities;

namespace Domain.Interfaces;

public interface ICityRepository
{
    Task AddAsync(City city);
    Task UpdateAsync(City city);
    Task DeleteAsync(int id);
    Task<City?> GetByIdAsync(int id);
    Task<List<City>> GetAllAsync(int pageNumber, int pageSize);
    Task<int> CountAsync();
    Task<List<City>> GetCitiesOfCountryAsync(int countryId, int pageNumber, int pageSize);
    Task<int> CountCitiesOfCountryAsync(int countryId);
}
