using System.Text.RegularExpressions;
using Domain.ExceptionsDomain;
using InvalidOperationException = System.InvalidOperationException;

namespace Domain;

public class Team
{
    private String? _teamName;
    private DateTime _creationDate;
    private string? _teamDescription;
    private int _maxUsers;
    private List<User> _ListUsers;
    private Match? _matchTeamName;
    private Match? _matchTeamDescription;
    private static readonly Regex RegexTeamName = new Regex(@"^(?=.{1,100}$)[a-zA-ZÀ-ÿ][a-zA-ZÀ-ÿ\s]*$");

    public string? TeamName
    {
        get { return _teamName; }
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
        get { return (DateTime)_creationDate; }
        set
        {
            if (value > DateTime.Now)
                throw new TeamException("The date of creation can not be in the future");
            if (value < new DateTime(1950, 5, 14))
                throw new TeamException("The date of creation is too old");

            _creationDate = value;
        }
    }
    public string? TeamDescription
    {
        get { return _teamDescription; }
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
        get{ return _maxUsers; }
        set
        {
            if(value <= 0)
                throw new TeamException("The maximum number of users cannot be 0");
            _maxUsers = value;
        } 
        
    }

    public List<User> ListUser
    {
        get { return _ListUsers;}
        set
        {
            if (!value.Any() || value == null)
                throw new TeamException("The ListUser can not be empty");
            ValidateListUser(value);
            _ListUsers = value;
        }
    } 

    
    public Team()
    {
        
    }

    public Team(string teamName,User creator)
    {
        ValidateAdmin(creator);
        TeamName = teamName;
    }
    
    public Team(string teamName,User creator, DateTime creationDate):this(teamName,creator)
    {
        CreationDate = creationDate;
    }
    public Team(string teamName,User creator, DateTime creationDate, string teamDescription):this(teamName,creator,creationDate)
    {
        TeamDescription = teamDescription;
    }
    public Team(string teamName,User creator, DateTime creationDate, string teamDescription, int maxUsers):this(teamName,creator,creationDate,teamDescription)
    {
        MaxUsers = maxUsers;
    }
    
    public Team(string teamName,User creator, DateTime creationDate, string teamDescription, int maxUsers, List<User> users):this(teamName,creator,creationDate,teamDescription, maxUsers)
    {
        ListUser = users;
    }
    
    private void ValidateTeamName(String teamName)
    {
        _matchTeamName = RegexTeamName.Match(teamName);
        
        if (teamName == "") throw new TeamException("The team name can not be empty");
    }
    private void ValidateTeamDescription(String teamDescription)
    {
        _matchTeamDescription = RegexTeamName.Match(teamDescription);
        
        if (teamDescription == "") throw new TeamException("The team description can not be empty");
    }

    private void ValidateListUser(List<User> users)
    {

        if (users.Count > _maxUsers)
        {
            throw new TeamException($"The list does not meet the condition of having less than {_maxUsers} users.");
        }
    }
    
    private void ValidateAdmin(User creator)
    {
        if (!creator.IsAdmin)
            throw new TeamException("Only administrators can create teams.");
    }
    
    
    /*public bool AddUser(User user, User administrator)
    {

        administrator.CheckPermissionsAdmin(administrator);

        if (ListUser.Count > _maxUsers) 
        {
            throw new InvalidOperationException("The maximum number of users has been exceeded.");
        }

        ListUser.Add(user);
        return true; 
    }*/

    
}