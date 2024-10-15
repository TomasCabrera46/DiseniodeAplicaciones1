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
    

    
    [TestInitialize]
    public void Setup()
    {
        _teamRepository = new TeamsRepositoryMemory();
        _userRepository = new UserRepositoryMemory();
        _panelRepository = new PanelRepositoryMemory();
        _usersBusinessLogic = new UsersBusinessLogic(_userRepository);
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
        User admin = new User { Rol = "administrator" };
        TeamDto newTeam = new TeamDto { Name = "Team A", Description = "Description", MaxUsers = 5 };
        List<string> members = new List<string> { "user1@example.com", "user2@example.com" };

        _teamLogic.CreateTeamToRepo(admin, newTeam, members);

        Team teamCreated = _teamRepository.FindByParameter("Team A");
        Assert.IsNotNull(teamCreated); 
        Assert.AreEqual("Team A", teamCreated.TeamName);
    }

    [TestMethod]
    [ExpectedException(typeof(TeamLogicException))]
    public void CreateTeamToRepo_TeamNameAlreadyExists_ThrowsException()
    {

        User admin = new User { Rol = "administrator" };
        TeamDto newTeam = new TeamDto { Name = "Team A", Description = "description" , MaxUsers = 10};
        List<string> members = new List<string> { "user1@example.com" };

        _teamLogic.CreateTeamToRepo(admin, newTeam, members);

        _teamLogic.CreateTeamToRepo(admin, newTeam, members);  
    }

    
    [TestMethod]
    public void UpdateTeam_AdminUser_UpdatesTeam()
    {

    
        User admin = new User { Rol = "administrator" };
        TeamDto teamDto = new TeamDto { Name = "Team A", Description = "Updated Description", MaxUsers = 10 };
        List<string> members = new List<string> { "user1@example.com", "user2@example.com" };

        TeamDto originalTeam = new TeamDto { Name = "Team A", Description = "Old Description", MaxUsers = 5 };
        
        _teamLogic.CreateTeamToRepo(admin, originalTeam, new List<string> { "user1@example.com" });

        _teamLogic.UpdateTeam(admin, teamDto, members, "Team A");

        Team updatedTeam = _teamRepository.FindByParameter("Team A");
        Assert.AreEqual("Updated Description", updatedTeam.TeamDescription); 
        Assert.AreEqual(10, updatedTeam.MaxUsers);  
    }

    [TestMethod]
    [ExpectedException(typeof(UserLogicException))]
    public void UpdateTeam_NonAdminUser_ThrowsException()
    {
       

        User nonAdmin = new User { Rol = "user" };
        TeamDto teamDto = new TeamDto { Name = "Team A", Description = "Updated Description" };
        List<string> members = new List<string> { "user1@example.com" };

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
        List<string> members = new List<string> { "user1@example.com" };
        
        User user = _usersBusinessLogic.ConvertDtoToDomain(userDto);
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
        User admin = new User { Rol = "administrator" };
        
        User newUser = new User { EmailAddress = "newuser@example.com" };
        
        TeamDto team = new TeamDto { Name = "Team A" , Description = "description", MaxUsers = 10, Members = new List<UserDto> {userDto} };
        List<string> members = new List<string> { "user1@example.com" };
        
        User user = _usersBusinessLogic.ConvertDtoToDomain(userDto);
        _userRepository.Add(user);
        
        _teamLogic.CreateTeamToRepo(admin, team, members);

        Team teamEntity = _teamRepository.FindByParameter("Team A");

        User result = _teamLogic.AddUserToTeam(newUser, admin, teamEntity);

        Assert.IsNotNull(result);  
        Assert.AreEqual(2, teamEntity.ListUser.Count);  
    }

    [TestMethod]
    [ExpectedException(typeof(UserLogicException))]
    public void AddUserToTeam_UserAlreadyInTeam_ThrowsException()
    {
       
        User admin = new User { Rol = "administrator" };
        User userExists = new User { EmailAddress = "user1@example.com" };
        TeamDto team = new TeamDto { Name = "Team A",Description = "description", MaxUsers = 5 };
        List<string> members = new List<string> { "user1@example.com" };

        _userRepository.Add(userExists);
        
        _teamLogic.CreateTeamToRepo(admin, team, members);

        Team teamEntity = _teamRepository.FindByParameter("Team A");

        _teamLogic.AddUserToTeam(userExists, admin, teamEntity);  
    }

    [TestMethod]
    public void RemoveTeam_AdminUser_RemovesTeam()
    {
        User admin = new User { Rol = "administrator" };
        TeamDto team = new TeamDto { Name = "Team A", Description = "description",MaxUsers = 10};
        List<string> members = new List<string> { "user1@example.com" };

        _teamLogic.CreateTeamToRepo(admin, team, members);

        _teamLogic.RemoveTeam(team, admin);

        Team removedTeam = _teamRepository.FindByParameter("Team A");
        Assert.IsNull(removedTeam);  
    }

    [TestMethod]
    [ExpectedException(typeof(TeamLogicException))]
    public void RemoveTeam_TeamHasPanels_ThrowsException()
    {
       
        User admin = new User { Rol = "administrator" };
        TeamDto teamDto = new TeamDto { Name = "Team A", Description = "description",MaxUsers = 10};
        List<string> members = new List<string> { "user1@example.com" };
        Team teamDom = _teamLogic.ConvertDtoToDomain(teamDto,members);

        PanelDto panel = new PanelDto{Name = "panel", Team = teamDto,Creator = admin, Description = "description", TeamName = "Team A"};
        _teamLogic.CreateTeamToRepo(admin, teamDto, members);
        
        Team teamEntity = _teamRepository.FindByParameter("Team A");

        _panelBusinessLogic.CreatePanelToTeam(panel,admin);

        _teamLogic.RemoveTeam(teamDto, admin);  
    }
    
    [TestMethod]
    public void RemoveUserFromTeam_AdminUser_RemovesUser()
    {

        User admin = new User { Rol = "administrator" };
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
        Team teamEntity = _teamRepository.FindByParameter("Team A");

        _teamLogic.RemoveUserFromTeam(userToRemove, admin, teamEntity);

        Assert.AreEqual(0, teamEntity.ListUser.Count);  
    }


    [TestMethod]
    [ExpectedException(typeof(TeamLogicException))]
    public void RemoveUserFromTeam_UserNotInTeam_ThrowsException()
    {
        

        User admin = new User { Rol = "administrator" };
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
        Team teamEntity = _teamRepository.FindByParameter("Team A");

        _teamLogic.RemoveUserFromTeam(userToRemove, admin, teamEntity);  
    }

  
}