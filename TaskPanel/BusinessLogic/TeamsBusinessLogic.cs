using Domain;
using Repository;

namespace BusinessLogic;

public class TeamsBusinessLogic
{
    private readonly IRepository<Team,string> _teamrepository;
    private readonly UsersBusinessLogic _userBusinessLogic;

    public TeamsBusinessLogic(IRepository<Team,string> teamRepository, UsersBusinessLogic userBusinessLogic)
    {
        _teamrepository = teamRepository;
        _userBusinessLogic = userBusinessLogic;
    }
    
    public TeamsBusinessLogic(IRepository<Team,String> teamRepository)
    {
        _teamrepository = teamRepository;
    }

    
    
}