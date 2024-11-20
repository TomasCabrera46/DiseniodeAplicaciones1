using Dtos;
namespace Dtos;

public class PanelTaskDto
{
 public int Id { get; set; }
 public string Title { get; set; }
 public string Description { get; set; }
 public string Priority { get; set; }
 public DateTime ExpirationDate { get; set; }
 public string Status { get; set; }
 
 public string PanelName { get; set; }
 public string PanelTeam { get; set; }
 
 public bool? Finished { get; set; }
 public int PanelId { get; set; }
 
 public int EstimateTime { get; set; }
 
 public int RealTime { get; set; }

}