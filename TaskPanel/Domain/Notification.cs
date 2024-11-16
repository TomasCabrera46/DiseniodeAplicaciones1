namespace Domain;

public class Notification
{
    
    public int Id { get; set; }

    public int UserId { get; set; }
    public virtual User User { get; set; }
    
    public String? Message { get; set; }

    public Notification()
    {
        
    }

    public Notification(string message)
    {
        Message = message;
    }
}