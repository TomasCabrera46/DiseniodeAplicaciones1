using System.Text.RegularExpressions;
using Domain.ExceptionsDomain;

namespace Domain;

public class Team
{
    private static readonly Regex RegexTeamName = new(@"^(?=.{1,100}$)[a-zA-ZÀ-ÿ][a-zA-ZÀ-ÿ\s]*$");

    private DateTime _creationDate;
    
    private List<Panel> _ListPanels;
    private Match? _matchTeamDescription;
    private Match? _matchTeamName;
    private int _maxUsers;
    private string? _teamDescription;
    private string? _teamName;


    public Team()
    {
        Users = new List<User>();
        Panels = new List<Panel>();
    }

    public Team(string teamName, User creator, DateTime creationDate, string teamDescription, int maxUsers,
        List<User> users)
    {
        ValidateAdmin(creator);
        TeamName = teamName;
        CreationDate = DateTime.Today;
        TeamDescription = teamDescription;
        MaxUsers = maxUsers;
        ValidateListUser(users);
        Users = new List<User>(users);
        Panels = new List<Panel>();
    }

    public int Id { get; set; }

    public virtual List<User> Users { get; set; }

    public virtual List<Panel> Panels { get; set; }

    public string? TeamName
    {
        get => _teamName;
        set
        {
            if (value == null)
                throw new TeamException("The name can not be null");
            ValidateTeamName(value);
            _teamName = value;
        }
    }

    public DateTime CreationDate
    {
        get => _creationDate;
        set
        {
            if (value == null)
                throw new TeamException("The creation date can not be null");
            if (value > DateTime.Now)
                throw new TeamException("The date of creation can not be in the future");
            if (value < new DateTime(1950, 5, 14))
                throw new TeamException("The date of creation is too old");

            _creationDate = value;
        }
    }

    public string? TeamDescription
    {
        get => _teamDescription;
        set
        {
            if (value == null)
                throw new TeamException("The description can not be null");
            ValidateTeamDescription(value);
            _teamDescription = value;
        }
    }

    public int MaxUsers
    {
        get => _maxUsers;
        set
        {
            if (value <= 0)
                throw new TeamException("The maximum number of users cannot be 0");
            _maxUsers = value;
        }
    }

    private void ValidateTeamName(string teamName)
    {
        _matchTeamName = RegexTeamName.Match(teamName);

        if (teamName == "") throw new TeamException("The team name can not be empty");
        if (!_matchTeamName.Success) throw new TeamException("The team name is not valid");

    }

    private void ValidateTeamDescription(string teamDescription)
    {
        _matchTeamDescription = RegexTeamName.Match(teamDescription);

        if (teamDescription == "") throw new TeamException("The team description can not be empty");
        if (!_matchTeamDescription.Success) throw new TeamException("The team description is not valid");

    }

    private void ValidateListUser(List<User> users)
    {
        if (users == null)
            throw new TeamException("The user list cannot be null.");
        if (users.Count == 0)
            throw new TeamException("The user list cannot be empty.");
        if (users.Count > MaxUsers)
            throw new TeamException($"The user list exceeds the maximum allowed number of users ({MaxUsers}).");
    }

    private void ValidateAdmin(User creator)
    {
        if (!creator.IsAdmin)
            throw new TeamException("Only administrators can create teams.");
    }
}