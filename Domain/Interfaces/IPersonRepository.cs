using Domain.Entities;

namespace Domain.Interfaces;

public interface IPersonRepository
{
    Task AddAsync(Person person);
    Task UpdateAsync(Person person);
    Task DeleteAsync(int id);
    Task<Person?> GetByIdAsync(int id);
    Task<List<Person>> GetAllAsync(int pageNumber, int pageSize);
    Task<int> CountAsync();
    Task<List<Person>> GetPeopleFromCityAsync(int cityId, int pageNumber, int pageSize);
    Task<int> CountPeopleFromCityAsync(int cityId);
}
