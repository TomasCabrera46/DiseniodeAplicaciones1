using Dtos;
namespace Dtos;

public class PanelDto
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public UserDto? Creator { get; set; }
    public TeamDto? Team { get; set; }
}