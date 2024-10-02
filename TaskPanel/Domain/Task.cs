using System.Text.RegularExpressions;
using Domain.ExceptionsDomain;

namespace Domain;

public class Task
{
    private String? _taskTitle;
    private String? _taskPriority;
    private String? _taskDescription;
    private DateTime _taskExpirationDate;
    // private Panel _taskPanel;
    private String? _taskStatus;
    // private Comment _taskComment;
    
    private Match? _matchTaskTitle;
    private static readonly Regex RegexTaskTitle = new Regex(@"^(?=.{1,100}$)[a-zA-ZÀ-ÿ][a-zA-ZÀ-ÿ\s]*$");
    
    
    public string? TaskTitle
    {
        get { return _taskTitle; }
        set
        {
            if (value == null)
                throw new TaskException("The title can not be null");
            ValidateTaskTitle(value);
            _taskTitle = value;
        }
         
    }

    public string? TaskPriority
    {
        get { return _taskPriority; }
        set
        {
            if (value == null)
                throw new TaskException("The Priority can not be null");
            ValidateTaskPriority(value);
            _taskPriority = value;
        }
    }
    public string? TaskDescription
    {
        get { return _taskDescription; }
        set
        {
            if (value == null)
                throw new TaskException("The description can not be null");
            ValidateTaskDescription(value);
            _taskDescription = value;
        }
    }

    public DateTime TaskExpirationDate
    {
        get { return (DateTime)_taskExpirationDate; }
        set
        {
            if (value < DateTime.Now)
                throw new TaskException("The expiration date can not be in the past");
            if (value > new DateTime(2200, 5, 14))
                throw new TaskException("The expiration date is too far ahead");
            if (value == DateTime.Now)
                throw new TaskException("The expiration can not be today");

            _taskExpirationDate = value;
        }
    }
    
    /*public Panel TaskPanel
    {
        get { return _taskPanel; }
        set
        {
            if (value == null)
                throw new TaskException("The task must have a panel associated");
            _taskPanel = value;
        }
    }*/

    public string? TaskStatus
    {
        get { return _taskStatus; }
        set
        {
            if (value == null)
                throw new TaskException("The status can not be null");
            ValidateTaskStatus(value);
            _taskStatus = value;
        }
    }
    
    /*public Comment TaskComment
    {
        get { return _taskComment; }
        set
        {
            if (value == null)
                throw new TaskException("The task must have a comment associated");
            _taskComment = value;
        }
    }*/

    public Task()
    {
        
    }

    public Task(string taskTitle)
    {
        TaskTitle = taskTitle;
    }
    public Task(string taskTitle,string taskPriority):this(taskTitle)
    {
        TaskPriority = taskPriority;
    }
    public Task(string taskTitle,string taskPriority, string taskDescription):this(taskTitle,taskPriority)
    {
        TaskDescription = taskDescription;
    }
    public Task(string taskTitle,string taskPriority, string taskDescription, DateTime taskExpirationDate):this(taskTitle,taskPriority,taskDescription)
    {
        TaskExpirationDate = taskExpirationDate;
    }
    /*public Task(string taskTitle,string taskPriority, string taskDescription, DateTime taskExpirationDate, Panel taskPanel):this(taskTitle,taskPriority,taskDescription,taskExpirationDate)
    {
        TaskPanel = taskPanel;
    }*/
    
    public Task(string taskTitle,string taskPriority, string taskDescription, DateTime taskExpirationDate,/*Panel taskPanel,*/ string taskStatus):this(taskTitle,taskPriority,taskDescription,taskExpirationDate/*,taskPanel*/)
    {
        TaskStatus = taskStatus;
    }
    
    /*public Task(string taskTitle,string taskPriority, string taskDescription, DateTime taskExpirationDate, Panel taskPanel, string taskStatus, Comment taskComment):this(taskTitle,taskPriority,taskDescription,taskExpirationDate,taskPanel,string Status)
    {
        TaskComment = taskComment;
    }*/
    
    private void ValidateTaskTitle(String taskTitle)
    {
        _matchTaskTitle = RegexTaskTitle.Match(taskTitle);
        
        if (taskTitle == "") throw new TaskException("The task title can not be empty");
    }
    
    private void ValidateTaskPriority(String taskPriority)
    {
        var lowerValue = taskPriority.ToLower();
    
        if (lowerValue != "high" && lowerValue != "medium" && lowerValue != "low")
        {
            throw new TaskException("The role must be 'high' or 'medium' or 'low'");
        }
    }
    private void ValidateTaskDescription(String taskDescription)
    {
        if (taskDescription == "") throw new TaskException("The task description can not be empty");
    }
    
    private void ValidateTaskStatus(String taskStatus)
    {
        var lowerValue = taskStatus.ToLower();
    
        if (lowerValue != "active" && lowerValue != "expired")
        {
            throw new TaskException("The status must be 'active' or 'expired'");
        }
    }
}