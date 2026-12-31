using Domain.Entities;

namespace Domain.Interfaces;

public interface ICountryRepository
{
    Task AddAsync(Country country);
    Task UpdateAsync(Country country);
    Task DeleteAsync(int id);
    Task<Country?> GetByIdAsync(int id);
    Task<List<Country>> GetAllAsync(int pageNumber, int pageSize);
    Task<int> CountAsync();
}
