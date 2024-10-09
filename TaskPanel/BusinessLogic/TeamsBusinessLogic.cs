using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Dtos;
using Repository;

namespace BusinessLogic;

public class TeamsBusinessLogic
{
    private readonly IRepository<Team,string> _teamrepository;
    private readonly UsersBusinessLogic _userBusinessLogic;

   
    
    public TeamsBusinessLogic(IRepository<Team,String> teamRepository, UsersBusinessLogic userBusinessLogic)
    {
        _teamrepository = teamRepository;
        _userBusinessLogic = userBusinessLogic;
    }
    
    public String CreateTeamToRepo(User administrator, TeamDto newTeam, List<string> members) //faltan TESTS
    {
        _userBusinessLogic.CheckPermissionsAdmin(administrator);
        var result = ConvertDtoToDomain(newTeam, members);
        if (result.ConvertedTeam != null)
        {
            if (!_teamrepository.Exists(result.ConvertedTeam.TeamName.ToLower()))
            {
                _teamrepository.Add(result.ConvertedTeam);
                return "";
            }
            else
            {
                return ("Ya existe un equipo con ese nombre.");
                
            }
        }
        else
        {
            return result.ErrorMessage;
        }
    }

    public string UpdateTeam(User admin, TeamDto teamDto , List<string> members)
    {
        bool isAdmin = _userBusinessLogic.CheckPermissionsAdmin(admin);
        string errorMessage = string.Empty;
        Team teamToModify = _teamrepository.FindByParameter(teamDto.Name);
        if (isAdmin)
        {
            try
            {
                teamToModify.TeamDescription = teamDto.Description;
                teamToModify.MaxUsers = teamDto.MaxUsers;
                teamToModify.ListUser = CreateListUsers(members);
            }
            catch (Exception ex)
            {
                errorMessage = $"Error updating user {teamDto.Name}: {ex.Message}";
            }
        }
        else
        {
            errorMessage = "Only an administrator can edit a team.";
        }

        return errorMessage;
    }

    public (TeamDto, List<string>) getTeamForFront(string name)
    {
        Team team = FindByParameter(name);
        List<string> members = new List<string>();
        if (team != null)
        {
            TeamDto teamDto = ConvertToDto(team);
            foreach (var memberdto in teamDto.Members)
            {
                members.Add(memberdto.Email);
            }
            if (teamDto != null)
            {
                return (teamDto, members);
            }
            return (null, null);
        }
        return (null, null);
    }

    public Team FindByParameter(string name)
    {
        return _teamrepository.FindByParameter(name);
    }
    
    
    public User AddUserToTeam(User user, User isAdministrator, Team team)
    {
        bool isAdmin = _userBusinessLogic.CheckPermissionsAdmin(isAdministrator);
        
        if (team.ListUser.Any(u => u.EmailAddress.ToLower().Equals(user.EmailAddress.ToLower(), StringComparison.OrdinalIgnoreCase)))
        {
            throw new UserLogicException("El usuario ya está en el equipo.");
        }
            
        if (isAdmin && team.ListUser.Count < team.MaxUsers)
        {
            team.ListUser.Add(user);
            _teamrepository.Update(team);
            return user;

        }
        return null;
    }

    public List<TeamDto> GetAll(User admin) //faltan TESTS
    {
        bool isAdmin = _userBusinessLogic.CheckPermissionsAdmin(admin);
        if (isAdmin)
        {
            return ConvertListToDto(_teamrepository.GetList().ToList());
        }

        return null;
    }


    public void RemoveTeam(Team team, User requester)
    {
        if (!_userBusinessLogic.CheckPermissionsAdmin(requester))
        {
            throw new TeamLogicException("Solo los administradores pueden eliminar equipos.");
        }

  
       if (team.ListPanel.Any()) 
        {
            throw new TeamLogicException("No se puede eliminar el equipo porque tiene paneles asociados.");
        }

        _teamrepository.Remove(team);
    }
    
    public void RemoveUserFromTeam(User userToRemove, User isAdmin, Team team)
    {
        
        _userBusinessLogic.CheckPermissionsAdmin(isAdmin);
        if (!team.ListUser.Contains(userToRemove))
        {
            throw new TeamLogicException("El usuario no es parte del equipo.");
        }
        _teamrepository.Update(team);
        team.ListUser.Remove(userToRemove);
    }
    
    public List<TeamDto> ConvertListToDto(List<Team> teams) //faltan TESTS
    {
        List<TeamDto> teamDtos = new List<TeamDto>();
        foreach (var team in teams)
        {
            TeamDto temp = ConvertToDto(team);
            teamDtos.Add(temp);
        }
        return teamDtos;
    }
    
    public TeamDto ConvertToDto(Team team) //faltan TESTS
    {
        if (team == null)
        {
            return null;
        }

        return new TeamDto
        {
            Name = team.TeamName,
            Description = team.TeamDescription,
            CreationDate = team.CreationDate,
            MaxUsers = team.MaxUsers,
            Members = _userBusinessLogic.ConvertListToDto(team.ListUser) 
        };
    }
    
    public (Team? ConvertedTeam, string? ErrorMessage) ConvertDtoToDomain(TeamDto teamDto, List<string> members) //faltan TESTS
    {
        try
        {
            if (teamDto == null)
            {
                throw new ArgumentNullException(nameof(teamDto), "TeamDto can not be null.");
            }
            return (new Team
            {
                TeamName = teamDto.Name,
                TeamDescription = teamDto.Description,
                CreationDate = DateTime.Today,
                MaxUsers = teamDto.MaxUsers,
                ListUser = CreateListUsers(members) 
            }, null);
        }
        catch (Exception ex)
        {
            // Captura cualquier excepción y devuelve el mensaje de error
            return (null, $"Error convering Dtos to Domain (Team): {ex.Message}");
        }
    }

    public List<User> CreateListUsers(List<string> members) //hacer tests
    {
        List<User> users = new List<User>();
        foreach (var email in members)
        {
            User u = _userBusinessLogic.FindUserByEmail(email);
            users.Add(u);
        }
        return users;
    }


}