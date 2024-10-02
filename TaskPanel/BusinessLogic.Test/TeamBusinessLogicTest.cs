using Domain;
using Repository;

namespace BusinessLogic.Test;

[TestClass]

public class TeamBusinessLogicTest
{
    private TeamsRepositoryMemory _teamRepository;
    private TeamsBusinessLogic _teamLogic;
    
    
    [TestInitialize]
    public void Setup()
    {
        _teamRepository = new TeamsRepositoryMemory();
        var userRepository = new UserRepositoryMemory();
        var userBuisnessLogic = new UsersBusinessLogic(userRepository);
        _teamLogic = new TeamsBusinessLogic(_teamRepository, userBuisnessLogic);
    }
    
    public IList<Team> GetListUsers(Team team)
    {
        return _teamRepository.GetList();
    }
    
    [TestMethod]
    public void AddUserAdministratorUserCorrectly()
    {
        User user = new User()
        {
            EmailAddress = "user@gmail.com",
            Name = "User",
            LastName = "LastName",
            Password = "Gg8-ttttt",
            DateOfBirth = new DateTime(1990, 1, 1),
            Rol = "user"
        };
        
        User admin = new User("Name", "Lastname", "emailadmin@gmail.com", new DateTime(1990, 1, 1), "Gg8-ttttt",
            "Administrator");
        string nameExpected = "TeamObli";
        DateTime creationDateExpected = new DateTime(1980, 12, 31);
        string descriptionExpected = "Proyect Team";
        int maxUsersExpected = 10;
        List<User> users = new List<User>
        {
            new User { Name = "UserOne" },
            new User { Name = "UserTwo" },
            new User { Name = "UserThree" }
        };
        
        Team team = new Team(nameExpected,admin, creationDateExpected, descriptionExpected, maxUsersExpected,users);

        User? adduser = _teamLogic.AddUserToTeam(user,admin,team);
        
        Assert.AreEqual(user,adduser);
    }
    
}