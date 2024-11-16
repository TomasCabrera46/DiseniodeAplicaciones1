using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Dtos;
using Microsoft.EntityFrameworkCore;
using Repository;

namespace BusinessLogic.Test;

[TestClass]

public class TeamBusinessLogicTest
{
    private TeamsRepositoryMemory _teamRepository;
    private TeamsBusinessLogic _teamLogic;
    private SqlContext _context;
    private UserRepositoryMemory _userRepository;
    private UsersBusinessLogic _usersBusinessLogic;
    private PanelRepositoryMemory _panelRepository;
    private PanelBusinessLogic _panelBusinessLogic;
    
    private User _admin;
    private User _user;
    private User _user2;
    private User _userAdd;
    private PanelDto _panel;
    private UserDto _userDto;
    private TeamDto _teamDto;
    private List<string> _members;



    [TestInitialize]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<SqlContext>()
            .UseInMemoryDatabase("TestDatabase")
            .Options;
        
        _context = new SqlContext(options);
        _teamRepository = new TeamsRepositoryMemory(_context);
        _userRepository = new UserRepositoryMemory(_context);
        _panelRepository = new PanelRepositoryMemory(_context);
        _usersBusinessLogic = new UsersBusinessLogic(_userRepository, new BinRepositoryMemory(_context));
        _teamLogic = new TeamsBusinessLogic(_teamRepository, _usersBusinessLogic,_panelRepository);
        _panelBusinessLogic = new PanelBusinessLogic(_panelRepository,_usersBusinessLogic,_teamRepository,_teamLogic, _userRepository);
        
        _context.Database.EnsureDeleted();
        _context.Database.EnsureCreated();
        
        _admin = new User
        {
            Name = "Juan",
            LastName = "Smith",
            EmailAddress = "juan.smith@domain.com",
            DateOfBirth = new DateTime(1990, 1, 1),
            Password = "Passw-123",
            Rol = "administrator"
        };

        _user = new User
        {
            Name = "Rafael",
            LastName = "Gonazalez",
            EmailAddress = "rafael@domain.com",
            DateOfBirth = new DateTime(1990, 1, 1),
            Password = "Passw-123",
            Rol = "user"
        };
        _user2 = new User
        {
            Name = "Diego",
            LastName = "Gonazalez",
            EmailAddress = "diego@domain.com",
            DateOfBirth = new DateTime(1990, 1, 1),
            Password = "Passw-123",
            Rol = "user"
        };
        
        _userAdd = new User
        {
            Name = "German",
            LastName = "Gonzalez",
            EmailAddress = "german@domain.com",
            DateOfBirth = new DateTime(1990, 1, 1),
            Password = "Passw-123",
            Rol = "user"
        };
        
        _userRepository.Add(_admin);
        _userRepository.Add(_user);
        _userRepository.Add(_user2);
        _userRepository.Add(_userAdd);
        
        _members = new List<string> { "user1@example.com", "newuser@example.com" };
        
        TeamDto team = new TeamDto
        {
            Name = "Team A",
            CreationDate = DateTime.Now,
            Description = "Description",
            MaxUsers = 5,
        };
        List<string> members = new List<string> { "juan.smith@domain.com","rafael@domain.com", "diego@domain.com" };
        _teamLogic.CreateTeamToRepo(_admin, team, members);
        
        _panel = new PanelDto
        {
            Name = "panel",
            Team = new TeamDto { Name = "Team A" },
            Creator = _admin,
            Description = "description",
            TeamName = "Team A"
        };
        
        _panelBusinessLogic.CreatePanelToTeam(_panel, _admin);
        
        _userDto = new UserDto
        {
            Name = "test",
            LastName = "testtest",
            DateOfBirth = new DateTime(1900, 01, 01),
            Password = "Gg8-tttttN",
            Rol = "user",
            Email = "user1@example.com"
        };

        _teamDto = new TeamDto
        {
            Name = "Team B",
            Description = "description",
            MaxUsers = 10,
            Members = new List<UserDto> { _userDto }
        };
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
    
    public IList<Team> GetListUsers(Team team)
    {
        return _teamRepository.GetList();
    }

    [TestMethod]
    public void CreateTeamToRepoAdminUserCreatesTeam()
    {
        TeamDto newTeam = new TeamDto { Name = "Team B", Description = "Description", MaxUsers = 5 };
        List<string> members = new List<string> { "juan.smith@domain.com","rafael@domain.com", "diego@domain.com" };
        _teamLogic.CreateTeamToRepo(_admin, newTeam, members);

        Team teamCreated = _teamRepository.FindByParameter("Team B");
        Assert.IsNotNull(teamCreated);
        Assert.AreEqual("Team B", teamCreated.TeamName);
    }

    [TestMethod]
    [ExpectedException(typeof(TeamLogicException))]
    public void CreateTeamToRepoTeamNameAlreadyExistsThrowsException()
    {
        TeamDto newTeam = new TeamDto { Name = "Team A", Description = "description" , MaxUsers = 10};
        List<string> members = new List<string> { "juan.smith@domain.com","rafael@domain.com", "diego@domain.com" };
        _teamLogic.CreateTeamToRepo(_admin, newTeam, members);
    }


    [TestMethod]
    public void UpdateTeamAdminUserUpdatesTeam()
    {
        TeamDto updateTeam = new TeamDto { Name = "Team A", Description = "Updated Description", MaxUsers = 10 };
        List<string> members = new List<string> { "juan.smith@domain.com", "diego@domain.com" };
        _teamLogic.UpdateTeam(_admin, updateTeam, members, "Team A");

        Team updatedTeam = _teamRepository.FindByParameter("Team A");
        Assert.AreEqual("Updated Description", updatedTeam.TeamDescription);
        Assert.AreEqual(10, updatedTeam.MaxUsers);
    }

    [TestMethod]
    [ExpectedException(typeof(UserLogicException))]
    public void UpdateTeamNonAdminUserThrowsException()
    {
        User nonAdmin = new User { Rol = "user" };
        TeamDto teamDto = new TeamDto { Name = "Team A", Description = "Updated Description" };
        List<string> members = new List<string> { "user1@example.com" };

        _teamLogic.UpdateTeam(nonAdmin, teamDto, members, "Team A");
    }

    [TestMethod]
    public void CheckUniqueNameUniqueNameDoesNotThrowException()
    {
        string uniqueName = "UniqueTeamName";

        _teamLogic.checkUniqueName(uniqueName);
    }


    [TestMethod]
    [ExpectedException(typeof(TeamLogicException))]
    public void CheckUniqueNameDuplicateNameThrowsException()
    {
        string duplicateName = "Team A";
        _teamLogic.checkUniqueName(duplicateName);
    }


    [TestMethod]
    public void GetTeamForFrontExistingTeamReturnsTeamAndMembers()
    {
        var result = _teamLogic.getTeamForFront("Team A");

        Assert.IsNotNull(result.Item1);
        Assert.AreEqual("Team A", result.Item1.Name);
        Assert.AreEqual(3, result.Item2.Count);
    }


    [TestMethod]
    [ExpectedException(typeof(TeamLogicException))]

    public void GetTeamForFrontNonExistingTeamReturnsNull()
    {

        string nonExistingTeamName = "NonExistingTeam";

        var result = _teamLogic.getTeamForFront(nonExistingTeamName);

    }

    [TestMethod]
    public void AddUsersToTeamAdminUserAddsUsersToTeam()
    {
        User userExists = new User { EmailAddress = "user1@example.com", Name = "User", LastName = "Test", DateOfBirth = new DateTime(1990, 1, 1), Password = "Passw-123", Rol = "user" };
        _userRepository.Add(userExists);
        User newUser = new User { EmailAddress = "newuser@example.com", Name = "NewUser", LastName = "Test", DateOfBirth = new DateTime(1990, 1, 1), Password = "Passw-123", Rol = "user" };
        _userRepository.Add(newUser);
        List<string> members = new List<string> { "user1@example.com", "newuser@example.com" };
        List<User> users = _teamLogic.CreateListUsers(members);
        _teamLogic.CreateTeamToRepo(_admin, _teamDto, users.Where(u => u != null).Select(u => u.EmailAddress).ToList());
        Team teamEntity = _teamRepository.FindByParameter("Team B");

        Assert.IsNotNull(teamEntity);
        Assert.AreEqual(2, teamEntity.Users.Count);
    }
    
    [TestMethod]
    public void RemoveTeamAdminUserRemovesTeam()
    {
        _panelBusinessLogic.DeletePanelFromTeam(_admin, _panel);
        TeamDto team = new TeamDto { Name = "Team A", Description = "description", MaxUsers = 10 };
        _teamLogic.RemoveTeam(team, _admin);

        Team removedTeam = _teamRepository.FindByParameter("Team A");
        Assert.IsNull(removedTeam);
    }

    [TestMethod]
    [ExpectedException(typeof(TeamLogicException))]
    public void RemoveTeamTeamHasPanelsThrowsException()
    {
        _panelBusinessLogic.DeletePanelFromTeam(_admin, _panel);
        _panelBusinessLogic.CreatePanelToTeam(_panel, _admin);
        TeamDto teamDto = new TeamDto { Name = "Team A" };
        _teamLogic.RemoveTeam(teamDto, _admin);
    }
    
    [TestMethod]
    public void GetAllAdminUserReturnsAllTeams()
    {
        var teams = _teamLogic.GetAll(_admin);
        Assert.IsNotNull(teams);
        Assert.AreEqual(1, teams.Count); // Ya que solo hay un equipo creado en el Setup
    }

    [TestMethod]
    [ExpectedException(typeof(UserLogicException))]
    public void GetAllNonAdminUserThrowsException()
    {
        _teamLogic.GetAll(_user);
    }

    [TestMethod]
    public void GetTeamsForUserAdminUserReturnsAllTeams()
    {
        var teams = _teamLogic.GetTeamsForUser(_admin);
        Assert.IsNotNull(teams);
        Assert.AreEqual(1, teams.Count); // Ya que solo hay un equipo creado en el Setup
    }

    [TestMethod]
    public void GetTeamsForUserNonAdminUserReturnsUserTeams()
    {
        var teams = _teamLogic.GetTeamsForUser(_user);
        Assert.IsNotNull(teams);
        Assert.AreEqual(1, teams.Count); // Ya que el usuario pertenece a un equipo en el Setup
    }

    [TestMethod]
    public void ConvertListToDtoReturnsCorrectDtoList()
    {
        var teams = _teamRepository.GetList().ToList();
        var teamDtos = _teamLogic.ConvertListToDto(teams);
        Assert.IsNotNull(teamDtos);
        Assert.AreEqual(teams.Count, teamDtos.Count);
    }
    
    [TestMethod]
    [ExpectedException(typeof(TeamLogicException))]
    public void GetTeamForFrontNonExistingTeamThrowsException()
    {
        _teamLogic.getTeamForFront("NonExistingTeam");
    }
    
    [TestMethod]
    public void ConvertToDtoNullTeamReturnsNull()
    {
        var result = _teamLogic.ConvertToDto(null);
        Assert.IsNull(result);
    }
    
    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void ConvertDtoToDomainNullTeamDtoThrowsException()
    {
        _teamLogic.ConvertDtoToDomain(null, new List<string>());
    }
    
    [TestMethod]
    public void CreateListUsersEmptyMembersReturnsEmptyList()
    {
        var result = _teamLogic.CreateListUsers(new List<string>());
        Assert.IsNotNull(result);
        Assert.AreEqual(0, result.Count);
    }
}

