using Dtos;
using Domain;
namespace Dtos;

public class PanelDto
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public User? Creator { get; set; }
    public TeamDto? Team { get; set; }
    public string? TeamName { get; set; }
}