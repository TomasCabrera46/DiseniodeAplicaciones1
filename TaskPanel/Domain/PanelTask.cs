using System.Text.RegularExpressions;
using Domain.ExceptionsDomain;

namespace Domain;

public class PanelTask
{
    private String? _taskTitle;
    private String? _taskPriority;
    private String? _taskDescription;
    private DateTime _taskExpirationDate;
    private String? _taskStatus;
    private List<Comment> _listComents;
    private bool _finished;
    private int _estimatedEffort; // hacer el resto de las cosas
    private int _realEffort;// lo  mismo
    private Match? _matchTaskTitle;
    private static readonly Regex RegexTaskTitle = new Regex(@"^(?=.{1,100}$)[a-zA-ZÀ-ÿ][a-zA-ZÀ-ÿ\s]*$");


    public int Id { get; set; }    
    
    public int PanelId {get; set;}
    
    public virtual Panel Panel { get; set; }
    public int? EpicId { get; set; }
    public virtual Epic? Epic { get; set; }
    
    public virtual List<Comment> Comments { get; set; }

    public int? BinId { get; set; }
    
    public virtual Bin? bin { get; set; }
    
    public Boolean Finished
    {
        get { return _finished; }
        set { _finished = value; }
    }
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


    public string? TaskStatus
    {
        get { return _taskStatus; }
        set
        {
            if (value == null)
                throw new TaskException("The status can not be null");
            ValidateTaskStatus(value);
            _taskStatus = value.ToLower();
        }
    }
    
    /*public Panel Panel
        {
            get {
                return _panel;
            }
            set => _panel = value ?? throw new PanelException("The panelTask must have a panel associated");
        }*/

    public bool IsInBin { get; set; } = false; 
    
    public int EstimateTime { get; set; }
    public int RealTime { get; set; }

        public PanelTask()
        {
            
    }

        public PanelTask(string taskTitle, string taskPriority, string taskDescription, DateTime taskExpirationDate,
            Panel panel, string taskStatus,int estimateTime, int realTime)
        {
            TaskTitle = taskTitle;
            TaskPriority = taskPriority;
            TaskDescription = taskDescription;
            Panel = panel;
            TaskExpirationDate = taskExpirationDate;
            EstimateTime = estimateTime;
            RealTime = 0;
            TaskStatus = taskStatus;
            Finished = false;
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

    private void ValidateTaskStatus(String taskStatus)
    {
        var lowerValue = taskStatus.ToLower();

        if (lowerValue != "active" && lowerValue != "expired")
        {
            throw new TaskException("The status must be 'active' or 'expired'");
        }
    }

    public bool IsExpired()
    {
        return _taskExpirationDate < DateTime.Now;
    }

    public void UpdateStatusPanelTask()
    {
        if (IsExpired())
        {
            _taskStatus = "expired";
        }
    }
}