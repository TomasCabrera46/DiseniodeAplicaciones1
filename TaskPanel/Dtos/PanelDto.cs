using Dtos;
using Domain;
namespace Dtos;

public class PanelDto
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public User? Creator { get; set; }
    public TeamDto? Team { get; set; }
    public TeamDto? TeamId { get; set; }
    public string? TeamName { get; set; }
}