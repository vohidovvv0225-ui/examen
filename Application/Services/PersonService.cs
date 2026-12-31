using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class PersonService(IPersonRepository repository, ICityRepository cityRepository, ILogger<PersonService> logger) : IPersonService
{
    public async Task<PagedResponse<PersonDto>> GetAllAsync(int pageNumber, int pageSize)
    {
        logger.LogInformation("Getting all people");
        try
        {
            var people = await repository.GetAllAsync(pageNumber, pageSize);
            return new PagedResponse<PersonDto>
            {
                Data = people.Select(ToDto).ToList(),
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalRecords = await repository.CountAsync()
            };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting people");
            throw;
        }
    }

    public async Task<PersonDto?> GetByIdAsync(int id)
    {
        logger.LogInformation("Getting person {PersonId}", id);
        try
        {
            var person = await repository.GetByIdAsync(id);
            return person is null ? null : ToDto(person);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting person {PersonId}", id);
            throw;
        }
    }

    public async Task<PagedResponse<PersonDto>> GetPeopleFromCityAsync(int cityId, int pageNumber, int pageSize)
    {
        logger.LogInformation("Getting people by city {CityId}", cityId);
        try
        {
            var people = await repository.GetPeopleFromCityAsync(cityId, pageNumber, pageSize);
            return new PagedResponse<PersonDto>
            {
                Data = people.Select(ToDto).ToList(),
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalRecords = await repository.CountPeopleFromCityAsync(cityId)
            };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting people by city {CityId}", cityId);
            throw;
        }
    }

    public async Task<bool> AddAsync(AddPersonDto dto)
    {
        try
        {
            if (await cityRepository.GetByIdAsync(dto.CityId) is null)
            {
                logger.LogWarning("City {CityId} not found", dto.CityId);
                return false;
            }
            await repository.AddAsync(new Person { Name = dto.Name, Age = dto.Age, CityId = dto.CityId });
            logger.LogInformation("Person created");
            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating person");
            throw;
        }
    }

    public async Task<bool> UpdateAsync(int id, UpdatePersonDto dto)
    {
        try
        {
            var person = await repository.GetByIdAsync(id);
            if (person is null) return false;
            if (await cityRepository.GetByIdAsync(dto.CityId) is null) return false;
            person.Name = dto.Name;
            person.Age = dto.Age;
            person.CityId = dto.CityId;
            await repository.UpdateAsync(person);
            logger.LogInformation("Person {PersonId} updated", id);
            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating person {PersonId}", id);
            throw;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        try
        {
            if (await repository.GetByIdAsync(id) is null) return false;
            await repository.DeleteAsync(id);
            logger.LogInformation("Person {PersonId} deleted", id);
            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting person {PersonId}", id);
            throw;
        }
    }

    private static PersonDto ToDto(Person person) => new()
    {
        Id = person.Id,
        Name = person.Name,
        Age = person.Age,
        CityId = person.CityId
    };
}
