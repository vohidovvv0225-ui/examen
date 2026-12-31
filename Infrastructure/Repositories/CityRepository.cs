using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CityRepository(AppDbContext context) : ICityRepository
{
    public async Task AddAsync(City city)
    {
        await context.Cities.AddAsync(city);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(City city)
    {
        context.Cities.Update(city);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var city = await context.Cities.FindAsync(id);
        if (city is null) return;
        context.Cities.Remove(city);
        await context.SaveChangesAsync();
    }

    public Task<City?> GetByIdAsync(int id) => context.Cities.FirstOrDefaultAsync(x => x.Id == id);

    public Task<List<City>> GetAllAsync(int pageNumber, int pageSize) => context.Cities
        .OrderBy(x => x.Id)
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

    public Task<int> CountAsync() => context.Cities.CountAsync();

    public Task<List<City>> GetCitiesOfCountryAsync(int countryId, int pageNumber, int pageSize) => context.Cities
        .Where(x => x.CountryId == countryId)
        .OrderBy(x => x.Id)
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

    public Task<int> CountCitiesOfCountryAsync(int countryId) => context.Cities.CountAsync(x => x.CountryId == countryId);
}
