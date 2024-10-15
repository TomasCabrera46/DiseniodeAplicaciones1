using Dtos;
namespace Dtos;

public class TeamDto
{
    public String? Name { get; set; }
    public DateTime CreationDate { get; set; }
    public string? Description { get; set; }
    public int MaxUsers { get; set; } 
    public List<UserDto> Members { get; set; } = new List<UserDto>(); 
    //public List<Panel> _ListPanels { get; set; }
}