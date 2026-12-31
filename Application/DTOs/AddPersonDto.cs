namespace Application.DTOs;

public class AddPersonDto
{
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
    public int CityId { get; set; }
}
