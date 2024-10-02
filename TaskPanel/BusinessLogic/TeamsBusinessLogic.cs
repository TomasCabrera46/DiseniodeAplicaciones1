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

    public User AddUserToTeam(User user, User requester, Team team)
    {
        if (_userBusinessLogic.CheckPermissionsAdmin(requester) && team.ListUser.Count < team.MaxUsers)
        {
            team.ListUser.Add(user);
            return user;
        }
        return null;
    }
    
}