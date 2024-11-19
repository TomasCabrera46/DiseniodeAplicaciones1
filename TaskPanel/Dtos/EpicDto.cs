using Dtos;
using Domain;
namespace Dtos;

public class EpicDto
{
    public int? Id { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? Priority { get; set; }
    public DateTime? ExpirationDate { get; set; }
    public PanelDto? Panel { get; set; }
    public int? PanelId { get; set; }
    
    public List<PanelTaskDto> PanelTasks { get; set; }
    public List<int> PanelTasksIds { get; set; }
}