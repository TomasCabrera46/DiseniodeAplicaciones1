using BusinessLogic.ExceptionBusinessLogic;
using Domain;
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
    
    public Team AddTeamToRepo(User administrator, Team newTeam)
    {
        _userBusinessLogic.CheckPermissionsAdmin(administrator);

        Team nameTeam = _teamrepository.FindByParameter(newTeam.TeamName);
        
        if (_teamrepository.Exists(newTeam.TeamName))
        {
            throw new TeamLogicException("Ya existe un equipo con ese nombre.");
        }
        
        _teamrepository.Add(newTeam);
        return newTeam;
    }
    
    public User AddUserToTeam(User user, User isAdministrator, Team team)
    {
        bool isAdmin = _userBusinessLogic.CheckPermissionsAdmin(isAdministrator);
        if (isAdmin && team.ListUser.Count < team.MaxUsers)
        {
            team.ListUser.Add(user);
            _teamrepository.Update(team);
            return user;

        }
        return null;
    }
    
    /*public void createPanel(string panelName,string panelDescription,  User user, Team team)
    {
        if (!team.ListUser.Contains(user) && !_userBusinessLogic.CheckPermissionsAdmin(user))
        {
            throw new UserLogicException("Solo los usuarios que pertenecen al equipo o los administradores del sistema pueden crear un panel.");
        }

        var panel = new Panel(panelName, panelDescription,user,team);
        team.ListPanel.Add(panel);

        _teamrepository.Update(team);
    }*/
    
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
    
    public void UpdateTeam(Team team, User requester, string? newName = null, string? newDescription = null, int? newMaxUsers = null)
    {
        _userBusinessLogic.CheckPermissionsAdmin(requester);

        if (newName != null && _teamrepository.Exists(newName) && !team.TeamName.Equals(newName, StringComparison.OrdinalIgnoreCase))
        {
            throw new TeamLogicException("Ya existe un equipo con ese nombre.");
        }

        if (newName != null)
        {
            team.TeamName = newName;
        }

        if (newDescription != null)
        {
            team.TeamDescription = newDescription;
        }

        if (newMaxUsers.HasValue)
        {
            team.MaxUsers = newMaxUsers.Value;
        }

        _teamrepository.Update(team);
    }


}