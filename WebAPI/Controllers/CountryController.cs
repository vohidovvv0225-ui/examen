using System.ComponentModel.DataAnnotations;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CountryController(ICountryService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResponse<CountryDto>>> GetAll([Range(1, 1000000)] int pageNumber = 1, [Range(1, 100)] int pageSize = 10)
        => Ok(await service.GetAllAsync(pageNumber, pageSize));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CountryDto>> GetById(int id)
    {
        var country = await service.GetByIdAsync(id);
        return country is null ? NotFound() : Ok(country);
    }

    [HttpPost]
    public async Task<IActionResult> Add(AddCountryDto dto)
    {
        await service.AddAsync(dto);
        return Ok("Country added");
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateCountryDto dto)
        => await service.UpdateAsync(id, dto) ? Ok("Country updated") : NotFound();

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
        => await service.DeleteAsync(id) ? Ok("Country deleted") : NotFound();
}
