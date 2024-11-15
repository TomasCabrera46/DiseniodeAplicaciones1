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
}