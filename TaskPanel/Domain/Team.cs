using System.Text.RegularExpressions;
using Domain.ExceptionsDomain;

namespace Domain;

public class Team
{
    private String? _teamName;
    private DateTime _creationDate;
    private string? _teamDescription;
    private int? _maxUsers;
    public static List<User> ListUser { get; set; } = new List<User>();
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

    public int MaxUsers { get; set; }
    
    public Team()
    {
        
    }

    public Team(string teamName)
    {
        TeamName = teamName;
    }
    
    public Team(string teamName, DateTime creationDate):this(teamName)
    {
        CreationDate = creationDate;
    }
    public Team(string teamName, DateTime creationDate, string teamDescription):this(teamName,creationDate)
    {
        TeamDescription = teamDescription;
    }
    public Team(string teamName, DateTime creationDate, string teamDescription, int maxUsers):this(teamName,creationDate,teamDescription)
    {
        MaxUsers = maxUsers;
        ListUser = new List<User>();
    }
    private void ValidateTeamName(String teamName)
    {
        _matchTeamName = RegexTeamName.Match(teamName);
        
        if (teamName == "") throw new UserException("The team name can not be empty");
    }
    private void ValidateTeamDescription(String teamDescription)
    {
        _matchTeamDescription = RegexTeamName.Match(teamDescription);
        
        if (teamDescription == "") throw new TeamException("The team description can not be empty");
    }
    
    public void AddUser(User user)
    {
        if (ListUser.Count >= MaxUsers)
        {
            throw new InvalidOperationException("Cannot add more users. Maximum limit reached.");
        }
        ListUser.Add(user);
    }
    /*public void CreateTeam(User creator, string teamName, DateTime creationDate, string teamDescription, int maxUsers, List<User> initialUsers)
    {
        // Validar que el creador del equipo sea un Administrador
        if (creator.Rol != "administrator")
            throw new TeamException("Only administrators can create a team.");

        // Validar que haya al menos un usuario para crear el equipo
        if (initialUsers == null || initialUsers.Count == 0)
            throw new TeamException("A team must have at least one user.");

        // Establecer las propiedades del equipo
        TeamName = teamName;
        CreationDate = creationDate;
        TeamDescription = teamDescription;
        MaxUsers = maxUsers;

        // Agregar el usuario creador al equipo si no está en la lista inicial
        if (!initialUsers.Contains(creator))
        {
            initialUsers.Add(creator);
        }

        // Validar que no se supere el límite de usuarios permitidos
        if (initialUsers.Count > MaxUsers)
            throw new InvalidOperationException("Cannot create a team with more than the maximum number of users.");

        // Agregar usuarios iniciales al equipo
        ListUser.AddRange(initialUsers);
    }*/
}