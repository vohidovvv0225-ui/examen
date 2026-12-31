namespace Application.DTOs;

public class UpdateCityDto
{
    public string Name { get; set; }=null!;
    public int Population { get; set; }
    public int CountryId { get; set; }
}
