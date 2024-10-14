using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Domain.ExceptionsDomain;
using Dtos;
using Repository;

namespace BusinessLogic.Test;

[TestClass]

public class TeamBusinessLogicTest
{
    private TeamsRepositoryMemory _teamRepository;
    private TeamsBusinessLogic _teamLogic;
    
    private UserRepositoryMemory _userRepository;
    private UsersBusinessLogic _usersBusinessLogic;
    
    private PanelRepositoryMemory _panelRepository;
    private PanelBusinessLogic _panelBusinessLogic;
    
    private BinBusinessLogic _binLogic;
    private BinRepositoryMemory _binRepository;

    
    [TestInitialize]
    public void Setup()
    {
        _teamRepository = new TeamsRepositoryMemory();
        _userRepository = new UserRepositoryMemory();
        _panelRepository = new PanelRepositoryMemory();
        _binRepository = new BinRepositoryMemory();
        _usersBusinessLogic = new UsersBusinessLogic(_userRepository);
        _binLogic = new BinBusinessLogic();
        _teamLogic = new TeamsBusinessLogic(_teamRepository, _usersBusinessLogic,_panelRepository);
        _panelBusinessLogic = new PanelBusinessLogic(_panelRepository,_usersBusinessLogic,_teamRepository,_teamLogic);
    }
   
    public IList<Team> GetListUsers(Team team)
    {
        return _teamRepository.GetList();
    }
    
    [TestMethod]
    public void CreateTeamToRepo_AdminUser_CreatesTeam()
    {
        var admin = new User { Rol = "administrator" };
        var newTeam = new TeamDto { Name = "Team A", Description = "Description", MaxUsers = 5 };
        var members = new List<string> { "user1@example.com", "user2@example.com" };

        _teamLogic.CreateTeamToRepo(admin, newTeam, members);

        var teamCreated = _teamRepository.FindByParameter("Team A");
        Assert.IsNotNull(teamCreated); 
        Assert.AreEqual("Team A", teamCreated.TeamName);
    }

    [TestMethod]
    [ExpectedException(typeof(TeamLogicException))]
    public void CreateTeamToRepo_TeamNameAlreadyExists_ThrowsException()
    {

        var admin = new User { Rol = "administrator" };
        var newTeam = new TeamDto { Name = "Team A", Description = "description" , MaxUsers = 10};
        var members = new List<string> { "user1@example.com" };

        _teamLogic.CreateTeamToRepo(admin, newTeam, members);

        _teamLogic.CreateTeamToRepo(admin, newTeam, members);  
    }

    
    [TestMethod]
    public void UpdateTeam_AdminUser_UpdatesTeam()
    {

    
        var admin = new User { Rol = "administrator" };
        var teamDto = new TeamDto { Name = "Team A", Description = "Updated Description", MaxUsers = 10 };
        var members = new List<string> { "user1@example.com", "user2@example.com" };

        var originalTeam = new TeamDto { Name = "Team A", Description = "Old Description", MaxUsers = 5 };
        
        _teamLogic.CreateTeamToRepo(admin, originalTeam, new List<string> { "user1@example.com" });

        _teamLogic.UpdateTeam(admin, teamDto, members, "Team A");

        var updatedTeam = _teamRepository.FindByParameter("Team A");
        Assert.AreEqual("Updated Description", updatedTeam.TeamDescription); 
        Assert.AreEqual(10, updatedTeam.MaxUsers);  
    }

    [TestMethod]
    [ExpectedException(typeof(UserLogicException))]
    public void UpdateTeam_NonAdminUser_ThrowsException()
    {
       

        var nonAdmin = new User { Rol = "user" };
        var teamDto = new TeamDto { Name = "Team A", Description = "Updated Description" };
        var members = new List<string> { "user1@example.com" };

        _teamLogic.UpdateTeam(nonAdmin, teamDto, members, "Team A"); 
    }

    [TestMethod]
    public void checkUniqueName_UniqueName_DoesNotThrowException()
    {
        string uniqueName = "UniqueTeamName";

        _teamLogic.checkUniqueName(uniqueName);  
    }
    
    
    [TestMethod]
    [ExpectedException(typeof(TeamLogicException))]
    public void checkUniqueName_DuplicateName_ThrowsException()
    {
        string duplicateName = "Team A";
        
        _teamLogic.CreateTeamToRepo(new User { Rol = "administrator" }, new TeamDto { Name = duplicateName, Description = "description", MaxUsers = 10}, new List<string> { "user1@example.com" });

        _teamLogic.checkUniqueName(duplicateName);  
    }

    
    [TestMethod]
    public void getTeamForFront_ExistingTeam_ReturnsTeamAndMembers()
    {
        UserDto userDto = new UserDto { 
            Name = "test", LastName = "testtest",
            DateOfBirth = new DateTime(1900,01,01), 
            Password = "Gg8-tttttN", 
            Rol = "user", 
            Email = "user1@example.com" 
        };
        TeamDto team = new TeamDto { Name = "Team A" , Description = "description", MaxUsers = 10, Members = new List<UserDto> {userDto} };
        var members = new List<string> { "user1@example.com" };
        
        var user = _usersBusinessLogic.ConvertDtoToDomain(userDto);
        _userRepository.Add(user);
        
        _teamLogic.CreateTeamToRepo(new User { Rol = "administrator" }, team, members);

        var result = _teamLogic.getTeamForFront("Team A");

        Assert.IsNotNull(result.Item1);  
        Assert.AreEqual("Team A", result.Item1.Name);
        Assert.AreEqual(1, result.Item2.Count);  
    }


    [TestMethod]
    [ExpectedException(typeof(TeamLogicException))]

    public void getTeamForFront_NonExistingTeam_ReturnsNull()
    {
    
        string nonExistingTeamName = "NonExistingTeam";

        var result = _teamLogic.getTeamForFront(nonExistingTeamName);

    }
    
    
    [TestMethod]
    public void AddUserToTeam_AdminUser_AddsUserToTeam()
    {
        UserDto userDto = new UserDto { 
            Name = "test", LastName = "testtest",
            DateOfBirth = new DateTime(1900,01,01), 
            Password = "Gg8-tttttN", 
            Rol = "user", 
            Email = "user1@example.com" 
        };
        var admin = new User { Rol = "administrator" };
        
        var newUser = new User { EmailAddress = "newuser@example.com" };
        
        TeamDto team = new TeamDto { Name = "Team A" , Description = "description", MaxUsers = 10, Members = new List<UserDto> {userDto} };
        var members = new List<string> { "user1@example.com" };
        
        var user = _usersBusinessLogic.ConvertDtoToDomain(userDto);
        _userRepository.Add(user);
        
        _teamLogic.CreateTeamToRepo(admin, team, members);

        var teamEntity = _teamRepository.FindByParameter("Team A");

        var result = _teamLogic.AddUserToTeam(newUser, admin, teamEntity);

        Assert.IsNotNull(result);  
        Assert.AreEqual(2, teamEntity.ListUser.Count);  
    }

    [TestMethod]
    [ExpectedException(typeof(UserLogicException))]
    public void AddUserToTeam_UserAlreadyInTeam_ThrowsException()
    {
       
        var admin = new User { Rol = "administrator" };
        var userExists = new User { EmailAddress = "user1@example.com" };
        var team = new TeamDto { Name = "Team A",Description = "description", MaxUsers = 5 };
        var members = new List<string> { "user1@example.com" };

        _userRepository.Add(userExists);
        
        _teamLogic.CreateTeamToRepo(admin, team, members);

        var teamEntity = _teamRepository.FindByParameter("Team A");

        _teamLogic.AddUserToTeam(userExists, admin, teamEntity);  
    }

    [TestMethod]
    public void RemoveTeam_AdminUser_RemovesTeam()
    {
        var admin = new User { Rol = "administrator" };
        var team = new TeamDto { Name = "Team A", Description = "description",MaxUsers = 10};
        var members = new List<string> { "user1@example.com" };

        _teamLogic.CreateTeamToRepo(admin, team, members);

        _teamLogic.RemoveTeam(team, admin);

        var removedTeam = _teamRepository.FindByParameter("Team A");
        Assert.IsNull(removedTeam);  
    }

    [TestMethod]
    [ExpectedException(typeof(TeamLogicException))]
    public void RemoveTeam_TeamHasPanels_ThrowsException()
    {
       
        var admin = new User { Rol = "administrator" };
        var teamDto = new TeamDto { Name = "Team A", Description = "description",MaxUsers = 10};
        var members = new List<string> { "user1@example.com" };
        var teamDom = _teamLogic.ConvertDtoToDomain(teamDto,members);

        var panel = new PanelDto{Name = "panel", Team = teamDto,Creator = admin, Description = "description", TeamName = "Team A"};
        _teamLogic.CreateTeamToRepo(admin, teamDto, members);
        
        var teamEntity = _teamRepository.FindByParameter("Team A");

        _panelBusinessLogic.CreatePanelToTeam(panel,admin);

        _teamLogic.RemoveTeam(teamDto, admin);  
    }
    
    [TestMethod]
    public void RemoveUserFromTeam_AdminUser_RemovesUser()
    {

        var admin = new User { Rol = "administrator" };
        User userToRemove = new User { 
            Name = "test", LastName = "testtest",
            DateOfBirth = new DateTime(1900,01,01), 
            Password = "Gg8-tttttN", 
            Rol = "user", 
            EmailAddress = "user1@example.com" 
        };        
        
        TeamDto team = new TeamDto { Name = "Team A" , Description = "description", MaxUsers = 10, Members = new List<UserDto> {} };
        
        User member = new User { 
            Name = "test", LastName = "testtest",
            DateOfBirth = new DateTime(1900,01,01), 
            Password = "Gg8-tttttN", 
            Rol = "user", 
            EmailAddress = "user1@example.com" 
        };

        _userRepository.Add(member);
        
        _teamLogic.CreateTeamToRepo(admin, team, new List<string> { "user1@example.com" });
        var teamEntity = _teamRepository.FindByParameter("Team A");

        _teamLogic.RemoveUserFromTeam(userToRemove, admin, teamEntity);

        Assert.AreEqual(0, teamEntity.ListUser.Count);  
    }


    [TestMethod]
    [ExpectedException(typeof(TeamLogicException))]
    public void RemoveUserFromTeam_UserNotInTeam_ThrowsException()
    {
        

        var admin = new User { Rol = "administrator" };
        User userToRemove = new User { 
            Name = "test", LastName = "testtest",
            DateOfBirth = new DateTime(1900,01,01), 
            Password = "Gg8-tttttN", 
            Rol = "user", 
            EmailAddress = "usernotinteam@example.com" 
        };        
        
        _userRepository.Add(userToRemove);

        
        TeamDto team = new TeamDto { Name = "Team A" , Description = "description", MaxUsers = 10, Members = new List<UserDto> {} };

        _teamLogic.CreateTeamToRepo(admin, team, new List<string> { "user1@example.com" });
        var teamEntity = _teamRepository.FindByParameter("Team A");

        _teamLogic.RemoveUserFromTeam(userToRemove, admin, teamEntity);  
    }

  
}