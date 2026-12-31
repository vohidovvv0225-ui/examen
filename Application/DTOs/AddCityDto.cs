namespace Application.DTOs;

public class AddCityDto
{
    public string Name { get; set; } = string.Empty;
    public int Population { get; set; }
    public int CountryId { get; set; }
}
