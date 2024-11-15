namespace Dtos;

public class PanelTaskDto
{
    public string Title { get; set; }
    public string Description { get; set; }
    public string Priority { get; set; }
    public DateTime ExpirationDate { get; set; }
    public string Status { get; set; }

    public string PanelName { get; set; }
    public string PanelTeam { get; set; }
}