using Domain;
using Repository;

namespace BusinessLogic.Test;

public class TeamBusinessLogicTest
{
    private TeamsRepositoryMemory _teamRepository;
    private TeamsBusinessLogic _teamLogic;
    
    
    [TestInitialize]
    public void Setup()
    {
        _teamRepository = new TeamsRepositoryMemory();
        _teamLogic = new TeamsBusinessLogic(_teamRepository);
    }
    
    public IList<Team> GetListUsers(Team team)
    {
        return _teamRepository.GetList();
    }
    
    
    
}