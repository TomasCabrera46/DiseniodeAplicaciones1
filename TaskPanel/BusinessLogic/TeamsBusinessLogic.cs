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

    public User AddUserToTeam(User user, User isAdministrator, Team team)
    {
        bool isAdmin = _userBusinessLogic.CheckPermissionsAdmin(isAdministrator);
        if (isAdmin && team.ListUser.Count < team.MaxUsers)
        {
            team.ListUser.Add(user);
            return user;
        }
        return null;
    }
    
    /*public void RemoveTeam(Team team, User requester)
    {
        // 1. Verificar si el usuario tiene permisos de administrador
        if (!_userBusinessLogic.CheckPermissionsAdmin(requester))
        {
            throw new TeamLogicException("Solo los administradores pueden eliminar equipos.");
        }

        // 2. Verificar si el equipo tiene paneles asociados
       /* if (team.Panels.Any()) // Si hay paneles asociados en la lista
        {
            throw new TeamLogicException("No se puede eliminar el equipo porque tiene paneles asociados.");
        }

        // 3. Eliminar el equipo
        _teamrepository.DelateUser(team.TeamName);
    }*/
    
    public void RemoveUserFromTeam(User userToRemove, User isAdmin, Team team)
    {
        
        _userBusinessLogic.CheckPermissionsAdmin(isAdmin);
        if (!team.ListUser.Contains(userToRemove))
        {
            throw new TeamLogicException("El usuario no es parte del equipo.");
        }
        team.ListUser.Remove(userToRemove);
    }
    

}