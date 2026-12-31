using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class CountryService(ICountryRepository repository, ILogger<CountryService> logger) : ICountryService
{
    public async Task<PagedResponse<CountryDto>> GetAllAsync(int pageNumber, int pageSize)
    {
        logger.LogInformation("Getting all countries");
        try
        {
            var countries = await repository.GetAllAsync(pageNumber, pageSize);
            return new PagedResponse<CountryDto>
            {
                Data = countries.Select(ToDto).ToList(),
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalRecords = await repository.CountAsync()
            };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting countries");
            throw;
        }
    }

    public async Task<CountryDto?> GetByIdAsync(int id)
    {
        logger.LogInformation("Getting country {CountryId}", id);
        try
        {
            var country = await repository.GetByIdAsync(id);
            return country is null ? null : ToDto(country);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting country {CountryId}", id);
            throw;
        }
    }

    public async Task AddAsync(AddCountryDto dto)
    {
        try
        {
            await repository.AddAsync(new Country { Name = dto.Name });
            logger.LogInformation("Country {CountryName} created", dto.Name);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating country {CountryName}", dto.Name);
            throw;
        }
    }

    public async Task<bool> UpdateAsync(int id, UpdateCountryDto dto)
    {
        try
        {
            var country = await repository.GetByIdAsync(id);
            if (country is null) return false;
            country.Name = dto.Name;
            await repository.UpdateAsync(country);
            logger.LogInformation("Country {CountryId} updated", id);
            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating country {CountryId}", id);
            throw;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        try
        {
            if (await repository.GetByIdAsync(id) is null) return false;
            await repository.DeleteAsync(id);
            logger.LogInformation("Country {CountryId} deleted", id);
            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting country {CountryId}", id);
            throw;
        }
    }

    private static CountryDto ToDto(Country country) => new()
    {
        Id = country.Id,
        Name = country.Name
    };
}
