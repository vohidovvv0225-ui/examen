using Application.DTOs;
using Application.Responses;

namespace Application.Interfaces;

public interface IPersonService
{
    Task<PagedResponse<PersonDto>> GetAllAsync(int pageNumber, int pageSize);
    Task<PersonDto?> GetByIdAsync(int id);
    Task<PagedResponse<PersonDto>> GetPeopleFromCityAsync(int cityId, int pageNumber, int pageSize);
    Task<bool> AddAsync(AddPersonDto dto);
    Task<bool> UpdateAsync(int id, UpdatePersonDto dto);
    Task<bool> DeleteAsync(int id);
}
