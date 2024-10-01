using System.Text.RegularExpressions;
using Domain.ExceptionsDomain;

namespace Domain;

public class Task
{
    private String? _taskTitle;
    private String? _taskPriority;
    private String? _taskDescription;
    
    private Match? _matchTaskTitle;
    private Match? _matchTaskDescription;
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
}