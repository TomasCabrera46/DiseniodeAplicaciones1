using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Domain.ExceptionsDomain;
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

        User admin = UserRepositoryMemory.userPreLoad[0];
        User user = UserRepositoryMemory.userPreLoad[1];
        Team team = TeamsRepositoryMemory.teamPreLoad[0];

        User? adduser = _teamLogic.AddUserToTeam(user, admin, team);

        Assert.AreEqual(user, adduser);
    }

    [TestMethod]
    [ExpectedException(typeof(UserLogicException))]
    public void AddUserAdministratorUserNoCorrectlyWithTheListUserEmpty()
    {
        string nameExpected = "TeamObli";
        DateTime creationDateExpected = new DateTime(1980, 12, 31);
        string descriptionExpected = "Proyect Team";
        int maxUsersExpected = 10;
        List<User> users = new List<User> { };


        User admin = UserRepositoryMemory.userPreLoad[0];
        User user = UserRepositoryMemory.userPreLoad[1];
        Team team = TeamsRepositoryMemory.teamPreLoad[0];

        
        Assert.ThrowsException<TeamLogicException>(() => { _teamLogic.AddUserToTeam(user, admin,team);});    
    }
    
    [TestMethod]
    public void JoinUserCannotAddIfNotAdministrator()
    {
        User admin = UserRepositoryMemory.userPreLoad[0];
        User user = UserRepositoryMemory.userPreLoad[1];
        Team team = TeamsRepositoryMemory.teamPreLoad[0];


     Assert.ThrowsException<UserLogicException>(() => _teamLogic.AddUserToTeam(admin, user,team));

    }
    
    [TestMethod]
    public void RemoveUserFromTeamUserNotInTeamThrowsException()
    {
        // Arrange
        var adminUser = UserRepositoryMemory.userPreLoad[0];
        Team team = TeamsRepositoryMemory.teamPreLoad[0];
        User userDelete = new User()
        {
            EmailAddress = "user@gmail.com",
            Name = "User",
            LastName = "LastName",
            Password = "Gg8-ttttt",
            DateOfBirth = new DateTime(1990, 1, 1),
            Rol = "user"
        };
        
       Assert.ThrowsException<TeamLogicException>(() => _teamLogic.RemoveUserFromTeam(userDelete, adminUser, team));
    }
    
    [TestMethod]
    public void RemoveUserFromTeamRequesterNotAdminThrowsException()
    {
        var adminUser = UserRepositoryMemory.userPreLoad[0];
        var user = UserRepositoryMemory.userPreLoad[1];
        Team team = TeamsRepositoryMemory.teamPreLoad[0];


         Assert.ThrowsException<UserLogicException>(() => _teamLogic.RemoveUserFromTeam(adminUser, user, team));

    }
    
    [TestMethod]
    public void RemoveUserFromTeam_AdminSuccessfullyRemovesUser()
    {
        var adminUser = UserRepositoryMemory.userPreLoad[0]; 
        var regularUser = UserRepositoryMemory.userPreLoad[1]; 
        Team team = TeamsRepositoryMemory.teamPreLoad[0];

        
        _teamLogic.RemoveUserFromTeam(regularUser, adminUser, team);

      
        Assert.IsFalse(team.ListUser.Contains(regularUser));
    
        Assert.IsTrue(team.ListUser.Contains(adminUser));
    }

}