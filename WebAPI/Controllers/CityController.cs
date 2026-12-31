using System.ComponentModel.DataAnnotations;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CityController(ICityService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResponse<CityDto>>> GetAll([Range(1, 1000000)] int pageNumber = 1, [Range(1, 100)] int pageSize = 10)
        => Ok(await service.GetAllAsync(pageNumber, pageSize));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CityDto>> GetById(int id)
    {
        var city = await service.GetByIdAsync(id);
        return city is null ? NotFound() : Ok(city);
    }

    [HttpGet("of-country/{countryId:int}")]
    public async Task<ActionResult<PagedResponse<CityDto>>> GetCitiesOfCountry(int countryId, [Range(1, 1000000)] int pageNumber = 1, [Range(1, 100)] int pageSize = 10)
        => Ok(await service.GetCitiesOfCountryAsync(countryId, pageNumber, pageSize));

    [HttpPost]
    public async Task<IActionResult> Add(AddCityDto dto)
    {
        return await service.AddAsync(dto) ? Ok("City added") : BadRequest("Country not found");
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateCityDto dto)
        => await service.UpdateAsync(id, dto) ? Ok("City updated") : NotFound("City or country not found");

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
        => await service.DeleteAsync(id) ? Ok("City deleted") : NotFound();
}
