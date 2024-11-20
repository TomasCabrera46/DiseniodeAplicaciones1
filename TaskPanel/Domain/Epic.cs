using System.Text.RegularExpressions;
using Domain.ExceptionsDomain;

namespace Domain;

public class Epic
{
    public int Id { get; set; }
    private String _title;
    private String _priority;
    private String _description;
    private DateTime _expirationDate;
    private Panel _panel;
    private Match? _matchEpicTitle;
    private Match? _matchEpicDescription;
    private static readonly Regex RegexEpicTitle = new Regex(@"^(?=.{1,100}$)[a-zA-ZÀ-ÿ][a-zA-ZÀ-ÿ\s]*$");
    public virtual List<PanelTask>? PanelTasks { get; set; }
    public int PanelId { get; set; }
    public virtual Panel Panel { get; set; }
    public string? Title
    {
        get { return _title; }
        set
        {
            if (value == null)
                throw new EpicException("The title can not be null");
            ValidateEpicTitle(value);
            _title = value;
        }
    }

    public string? Priority
    {
        get { return _priority; }
        set
        {
            if (value == null)
                throw new EpicException("The Priority can not be null");
            ValidateEpicPriority(value);
            _priority = value;
        }
    }

    public string? Description
    {
        get { return _description; }
        set
        {
            if (value == null)
                throw new EpicException("The description can not be null");
            ValidateEpicDescription(value);
            _description = value;
        }
    }

    public DateTime ExpirationDate
    {
        get { return _expirationDate; }
        set
        {
            if (value == default)
                throw new EpicException("The expiration date can not be null");
            if (value.Date < DateTime.Today)
                throw new EpicException("The expiration date can not be in the past");
            if (value.Date == DateTime.Today)
                throw new EpicException("The expiration can not be today");
            if (value.Date > new DateTime(2200, 5, 14))
                throw new EpicException("The expiration date is too far ahead");

            _expirationDate = value;
        }
    }

    private void ValidateEpicTitle(String title)
    {
        _matchEpicTitle = RegexEpicTitle.Match(title);
        if (title == "") throw new EpicException("The task title can not be empty");
    }

    private void ValidateEpicPriority(String taskPriority)
    {
        if (string.IsNullOrWhiteSpace(taskPriority))
            throw new EpicException("The priority can not be empty.");
        var lowerValue = taskPriority.ToLower();
        if (lowerValue != "high" && lowerValue != "medium" && lowerValue != "low")
            throw new EpicException("The priority must be 'high' or 'medium' or 'low'.");
    }

    private void ValidateEpicDescription(String taskDescription)
    {
        if (string.IsNullOrWhiteSpace(taskDescription))
            throw new EpicException("The description can not be empty.");
        _matchEpicDescription = RegexEpicTitle.Match(taskDescription);
    }

    public Epic(string title, string priority, string description, DateTime expirationDate, Panel panel)
    {
        Title = title;
        Priority = priority;
        Description = description;
        ExpirationDate = expirationDate;
        Panel = panel ?? throw new EpicException("The panel can not be null");
        PanelTasks = new List<PanelTask>();
        
    }

    public Epic()
    {
    }
}