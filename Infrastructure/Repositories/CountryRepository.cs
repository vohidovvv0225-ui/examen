using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CountryRepository(AppDbContext context) : ICountryRepository
{
    public async Task AddAsync(Country country)
    {
        await context.Countries.AddAsync(country);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Country country)
    {
        context.Countries.Update(country);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var country = await context.Countries.FindAsync(id);
        if (country is null) return;
        context.Countries.Remove(country);
        await context.SaveChangesAsync();
    }

    public Task<Country?> GetByIdAsync(int id) => context.Countries.FirstOrDefaultAsync(x => x.Id == id);

    public Task<List<Country>> GetAllAsync(int pageNumber, int pageSize) => context.Countries
        .OrderBy(x => x.Id)
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

    public Task<int> CountAsync() => context.Countries.CountAsync();
}
