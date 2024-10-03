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
    public void InsertTeamCorrecly()
    {
        Team newTeam = new Team("InsertTeamTest", UserRepositoryMemory.userPreLoad[0], new DateTime(1990, 1, 1),
            "InsertTeamTestTestTest", 10, UserRepositoryMemory.userPreLoad, new List<Panel>());
        User admin = UserRepositoryMemory.userPreLoad[0];

        Team insertTeam = _teamLogic.AddTeamToRepo(admin,newTeam);
        
        Assert.AreEqual(newTeam, insertTeam);

    }
    
    [TestMethod]
    [ExpectedException(typeof(UserLogicException))]
    public void InsertTeamNoCorreclyWithUser()
    {
        Team newTeam = new Team("InsertTeamTest", UserRepositoryMemory.userPreLoad[0], new DateTime(1990, 1, 1),
            "InsertTeamTestTestTest", 10, UserRepositoryMemory.userPreLoad, new List<Panel>());
        User user = UserRepositoryMemory.userPreLoad[1];

        Team insertTeam = _teamLogic.AddTeamToRepo(user,newTeam);
        
        Assert.ThrowsException<TeamLogicException>(() => { _teamLogic.AddTeamToRepo(user, newTeam);});    

    }
    
    [TestMethod]
    public void AddTeamDuplicateTeamNameThrowsException()
    {
        User admin = UserRepositoryMemory.userPreLoad[0];
        Team team1 = new Team { TeamName = "Equipo Duplicado" };
        Team team2 = new Team { TeamName = "Equipo Duplicado" };

        _teamLogic.AddTeamToRepo(admin,team1);
        
        Assert.ThrowsException<TeamLogicException>(() => {_teamLogic.AddTeamToRepo(admin,team2);
        });    
        
    }
    
    //Hasta aca insertar equipos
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
    
    //Hasta aca unir usuarios
    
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
    public void RemoveUserFromTeamAdminSuccessfullyRemovesUser()
    {
        var adminUser = UserRepositoryMemory.userPreLoad[0]; 
        var regularUser = UserRepositoryMemory.userPreLoad[1]; 
        Team team = TeamsRepositoryMemory.teamPreLoad[0];

        
        _teamLogic.RemoveUserFromTeam(regularUser, adminUser, team);

      
        Assert.IsFalse(team.ListUser.Contains(regularUser));
    
        Assert.IsTrue(team.ListUser.Contains(adminUser));
    }
    
    //Hasta aca remover usuarios del equipo
    
    
    [TestMethod]
    public void RemoveTeamCorrectlyRemovesTeam()
    {
        var adminUser = UserRepositoryMemory.userPreLoad[0]; 
        Team team = TeamsRepositoryMemory.teamPreLoad[0];
        team.ListPanel.Clear(); 

        _teamLogic.RemoveTeam(team, adminUser);

        Assert.IsFalse(_teamRepository.GetList().Contains(team), "El equipo no fue eliminado correctamente.");
    }
    
    [TestMethod]
    public void RemoveTeamNonAdminUserThrowsException()
    {
        User nonAdmin = UserRepositoryMemory.userPreLoad[1];
        Team team = TeamsRepositoryMemory.teamPreLoad[0];

        
        Assert.ThrowsException<UserLogicException>(() => _teamLogic.RemoveTeam(team,nonAdmin));
        
    }
    
    [TestMethod]
    public void RemoveTeamTeamWithPanelsThrowsException()
    {
        User admin = UserRepositoryMemory.userPreLoad[0];
        Team team = TeamsRepositoryMemory.teamPreLoad[0];
        team.ListPanel.Add(new Panel()); 


        Assert.ThrowsException<TeamLogicException>(() => _teamLogic.RemoveTeam(team,admin));
    }
    
    
    //Hasta aca eliminar equipos
    
    [TestMethod]
    public void UpdateTeamCorrectlyUpdatesName()
    {
        User admin = UserRepositoryMemory.userPreLoad[0];
        Team team = TeamsRepositoryMemory.teamPreLoad[0];
        string newName = "New Name";

        _teamLogic.UpdateTeam(team, admin, newName: newName);

        Assert.AreEqual(newName, team.TeamName);
    }

    [TestMethod]
    public void UpdateTeam_CorrectlyUpdatesDescription()
    {
        User admin = UserRepositoryMemory.userPreLoad[0];
        Team team = TeamsRepositoryMemory.teamPreLoad[0];
        string newDescription = "New Description";

        _teamLogic.UpdateTeam(team, admin, newDescription: newDescription);

        Assert.AreEqual(newDescription, team.TeamDescription);
    }

    [TestMethod]
    public void UpdateTeam_CorrectlyUpdatesMaxUsers()
    {
        User admin = UserRepositoryMemory.userPreLoad[0];
        Team team = TeamsRepositoryMemory.teamPreLoad[0];
        int newMaxUsers = 50;

        _teamLogic.UpdateTeam(team, admin, newMaxUsers: newMaxUsers);

        Assert.AreEqual(newMaxUsers, team.MaxUsers);
    }

    [TestMethod]
    public void UpdateTeam_NonAdminUserThrowsException()
    {
        User nonAdmin = UserRepositoryMemory.userPreLoad[1];
        Team team = TeamsRepositoryMemory.teamPreLoad[0];
        string newName = "New Name";


        Assert.ThrowsException<UserLogicException>(() => { _teamLogic.UpdateTeam(team, nonAdmin, newName: newName);});    

    }

    [TestMethod]
    public void UpdateTeam_DuplicateTeamNameThrowsException()
    {
        User admin = UserRepositoryMemory.userPreLoad[0];
        Team team1 = TeamsRepositoryMemory.teamPreLoad[0];
        Team team2 = new Team { TeamName = "Equipo Existente" };
        _teamRepository.Add(team2);
        

        Assert.ThrowsException<TeamLogicException>(() => { _teamLogic.UpdateTeam(team1, admin, newName: "Equipo Existente");});    
    }
    
    //Hasta aca modificar equipo
    
    
}