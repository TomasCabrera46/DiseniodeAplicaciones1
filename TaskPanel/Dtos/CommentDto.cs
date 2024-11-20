using Domain;
using Dtos;

namespace Dtos;

public class CommentDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Body { get; set; }
    public DateTime CreationDate { get; set; }
    public DateTime? ResolvedDate { get; set; }
    
    public User? CreatorComment { get; set; }

    public string UserResolvedEmail { get; set; }
    public bool Resolved { get; set; }
    public string TaskTitle { get; set; }
    public string PanelName { get; set; }
    public string PanelTeam { get; set; }
}