using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class PersonRepository(AppDbContext context) : IPersonRepository
{
    public async Task AddAsync(Person person)
    {
        await context.People.AddAsync(person);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Person person)
    {
        context.People.Update(person);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var person = await context.People.FindAsync(id);
        if (person is null) return;
        context.People.Remove(person);
        await context.SaveChangesAsync();
    }

    public Task<Person?> GetByIdAsync(int id) => context.People.FirstOrDefaultAsync(x => x.Id == id);

    public Task<List<Person>> GetAllAsync(int pageNumber, int pageSize) => context.People
        .OrderBy(x => x.Id)
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

    public Task<int> CountAsync() => context.People.CountAsync();

    public Task<List<Person>> GetPeopleFromCityAsync(int cityId, int pageNumber, int pageSize) => context.People
        .Where(x => x.CityId == cityId)
        .OrderBy(x => x.Id)
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

    public Task<int> CountPeopleFromCityAsync(int cityId) => context.People.CountAsync(x => x.CityId == cityId);
}
