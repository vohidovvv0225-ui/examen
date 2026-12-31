using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class CityService(ICityRepository repository, ICountryRepository countryRepository, ILogger<CityService> logger) : ICityService
{
    public async Task<PagedResponse<CityDto>> GetAllAsync(int pageNumber, int pageSize)
    {
        logger.LogInformation("Getting all cities");
        try
        {
            var cities = await repository.GetAllAsync(pageNumber, pageSize);
            return new PagedResponse<CityDto>
            {
                Data = cities.Select(ToDto).ToList(),
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalRecords = await repository.CountAsync()
            };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting cities");
            throw;
        }
    }

    public async Task<CityDto?> GetByIdAsync(int id)
    {
        logger.LogInformation("Getting city {CityId}", id);
        try
        {
            var city = await repository.GetByIdAsync(id);
            return city is null ? null : ToDto(city);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting city {CityId}", id);
            throw;
        }
    }

    public async Task<PagedResponse<CityDto>> GetCitiesOfCountryAsync(int countryId, int pageNumber, int pageSize)
    {
        logger.LogInformation("Getting cities by country {CountryId}", countryId);
        try
        {
            var cities = await repository.GetCitiesOfCountryAsync(countryId, pageNumber, pageSize);
            return new PagedResponse<CityDto>
            {
                Data = cities.Select(ToDto).ToList(),
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalRecords = await repository.CountCitiesOfCountryAsync(countryId)
            };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting cities by country {CountryId}", countryId);
            throw;
        }
    }

    public async Task<bool> AddAsync(AddCityDto dto)
    {
        try
        {
            if (await countryRepository.GetByIdAsync(dto.CountryId) is null)
            {
                logger.LogWarning("Country {CountryId} not found", dto.CountryId);
                return false;
            }
            await repository.AddAsync(new City { Name = dto.Name, Population = dto.Population, CountryId = dto.CountryId });
            logger.LogInformation("City {CityName} created", dto.Name);
            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating city {CityName}", dto.Name);
            throw;
        }
    }

    public async Task<bool> UpdateAsync(int id, UpdateCityDto dto)
    {
        try
        {
            var city = await repository.GetByIdAsync(id);
            if (city is null) return false;
            if (await countryRepository.GetByIdAsync(dto.CountryId) is null) return false;
            city.Name = dto.Name;
            city.Population = dto.Population;
            city.CountryId = dto.CountryId;
            await repository.UpdateAsync(city);
            logger.LogInformation("City {CityId} updated", id);
            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating city {CityId}", id);
            throw;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        try
        {
            if (await repository.GetByIdAsync(id) is null) return false;
            await repository.DeleteAsync(id);
            logger.LogInformation("City {CityId} deleted", id);
            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting city {CityId}", id);
            throw;
        }
    }

    private static CityDto ToDto(City city) => new()
    {
        Id = city.Id,
        Name = city.Name,
        Population = city.Population,
        CountryId = city.CountryId
    };
}
