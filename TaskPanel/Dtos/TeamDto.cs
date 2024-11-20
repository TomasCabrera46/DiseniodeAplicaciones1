namespace Dtos;

public class TeamDto
{
    public string? Name { get; set; }
    public DateTime CreationDate { get; set; }
    public string? Description { get; set; }
    public int MaxUsers { get; set; }
    public List<UserDto> Members { get; set; } = new();
}