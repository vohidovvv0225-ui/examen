using System.ComponentModel.DataAnnotations;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PersonController(IPersonService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResponse<PersonDto>>> GetAll([Range(1, 1000000)] int pageNumber = 1, [Range(1, 100)] int pageSize = 10)
        => Ok(await service.GetAllAsync(pageNumber, pageSize));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PersonDto>> GetById(int id)
    {
        var person = await service.GetByIdAsync(id);
        return person is null ? NotFound() : Ok(person);
    }

    [HttpGet("from-city/{cityId:int}")]
    public async Task<ActionResult<PagedResponse<PersonDto>>> GetPeopleFromCity(int cityId, [Range(1, 1000000)] int pageNumber = 1, [Range(1, 100)] int pageSize = 10)
        => Ok(await service.GetPeopleFromCityAsync(cityId, pageNumber, pageSize));

    [HttpPost]
    public async Task<IActionResult> Add(AddPersonDto dto)
    {
        return await service.AddAsync(dto) ? Ok("Person added") : BadRequest("City not found");
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdatePersonDto dto)
        => await service.UpdateAsync(id, dto) ? Ok("Person updated") : NotFound("Person or city not found");

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
        => await service.DeleteAsync(id) ? Ok("Person deleted") : NotFound();
}
