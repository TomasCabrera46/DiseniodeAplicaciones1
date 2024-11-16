using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Dtos;
using Microsoft.EntityFrameworkCore;
using Repository;


namespace BusinessLogic.Test;

[TestClass]


public class PanelBusinessLogicTest
{
    private PanelRepositoryMemory _panelRepository;
    private TeamsRepositoryMemory _teamRepository;
    private UserRepositoryMemory _userRepository;
    private PanelTasksRepositoryMemory _taskRepository;
    private UsersBusinessLogic _usersLogic;
    private PanelBusinessLogic _panelLogic;
    private TeamsBusinessLogic _teamLogic;
    //private SessionBusinessLogic _sessionBusinessLogic;
    private SqlContext _context;
    private BinBusinessLogic _binLogic;
    private BinRepositoryMemory _binRepository;

    private User _admin;
    private User _user;
    private User _user2;
    //private User _userAdd;
    private PanelDto _panel;
    //private UserDto _userDto;
    //private TeamDto _teamDto;
    //private List<string> _members;


    [TestInitialize]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<SqlContext>()
            .UseInMemoryDatabase("TestDatabase")
            .Options;

        _context = new SqlContext(options);
        _panelRepository = new PanelRepositoryMemory(_context);
        _teamRepository = new TeamsRepositoryMemory(_context);
        _userRepository = new UserRepositoryMemory(_context);
        _taskRepository = new PanelTasksRepositoryMemory(_context);
        _usersLogic = new UsersBusinessLogic(_userRepository, new BinRepositoryMemory(_context));
        //_binLogic = new BinBusinessLogic(_taskRepository, _binRepository, _sessionBusinessLogic);
        _teamLogic = new TeamsBusinessLogic(_teamRepository, _usersLogic, _panelRepository);
        _panelLogic =
            new PanelBusinessLogic(_panelRepository, _usersLogic, _teamRepository, _teamLogic, _userRepository);
        _teamLogic = new TeamsBusinessLogic(_teamRepository, _usersLogic, _panelRepository);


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

        /*_userAdd = new User
        {
            Name = "German",
            LastName = "Gonzalez",
            EmailAddress = "german@domain.com",
            DateOfBirth = new DateTime(1990, 1, 1),
            Password = "Passw-123",
            Rol = "user"
        };*/

        _userRepository.Add(_admin);
        _userRepository.Add(_user);
        _userRepository.Add(_user2);
        //_userRepository.Add(_userAdd);

        //_members = new List<string> { "user1@example.com", "newuser@example.com" };

        TeamDto team = new TeamDto
        {
            Name = "Team A",
            CreationDate = DateTime.Now,
            Description = "Description",
            MaxUsers = 5,
        };
        List<string> members = new List<string> { "juan.smith@domain.com", "rafael@domain.com"};
        _teamLogic.CreateTeamToRepo(_admin, team, members);

        _panel = new PanelDto
        {
            Name = "panel",
            Team = new TeamDto { Name = "Team A" },
            Creator = _admin,
            Description = "description",
            TeamName = "Team A"
        };

        _panelLogic.CreatePanelToTeam(_panel, _admin);

        /*_userDto = new UserDto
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
        };*/

    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    [TestMethod]
    public void CreatePanelAdminUserCreatesPanel()
    {
        // Arrange
        PanelDto newPanel = new PanelDto
            { Name = "Panel X", Description = "Panel description", TeamName = "Team A", Creator = _admin };

        // Act
        _panelLogic.CreatePanelToTeam(newPanel, _admin);

        // Assert
        Panel panelCreated = _panelRepository.FindByParameter("Panel X");
        Assert.IsNotNull(panelCreated);
        Assert.AreEqual("Panel X", panelCreated.PanelName);
        Assert.AreEqual(_admin.Id, panelCreated.CreatorUser.Id);
    }

    [TestMethod]
    public void CreatePanel_NonAdminUserInTeam_CreatesPanel()
    {
        // Arrange
        PanelDto newPanel = new PanelDto
            { Name = "Panel Y", Description = "Panel description", TeamName = "Team A", Creator = _user };

        // Act
        _panelLogic.CreatePanelToTeam(newPanel, _user);

        // Assert
        Panel panelCreated = _panelRepository.FindByParameter("Panel Y");
        Assert.IsNotNull(panelCreated);
        Assert.AreEqual("Panel Y", panelCreated.PanelName);
        Assert.AreEqual(_user.Id, panelCreated.CreatorUser.Id);
    }

    [TestMethod]
    [ExpectedException(typeof(PanelLogicException))]
    public void CreatePanel_NonAdminUserNotInTeam_ThrowsException()
    {
        // Arrange
        User nonTeamUser = new User
        {
            Name = "NonTeamUser",
            LastName = "Doe",
            EmailAddress = "nonteamuser@domain.com",
            DateOfBirth = new DateTime(1990, 1, 1),
            Password = "Passw-123",
            Rol = "user"
        };
        _userRepository.Add(nonTeamUser);
        PanelDto newPanel = new PanelDto
        {
            Name = "Panel Z",
            Description = "Panel description",
            TeamName = "Team A",
            Creator = nonTeamUser
        };

        // Act
        _panelLogic.CreatePanelToTeam(newPanel, nonTeamUser);
    }

    [TestMethod]
    public void DeletePanel_AdminUser_DeletesPanel()
    {
        // Arrange
        PanelDto panelToDelete = new PanelDto { Name = "panel", TeamName = "Team A", Creator = _admin };

        // Act
        _panelLogic.DeletePanelFromTeam(_admin, panelToDelete);

        // Assert
        Panel panelDeleted = _panelRepository.FindByParameter("panel");
        Assert.IsNull(panelDeleted);
    }

    [TestMethod]
    [ExpectedException(typeof(PanelLogicException))]
    public void DeletePanel_WithTasks_ThrowsException()
    {
        // Arrange
        Panel panel = _panelRepository.FindByParameter("panel");
        PanelTask task = new PanelTask { TaskTitle = "Task 1", Panel = panel };
        _taskRepository.Add(task);
        PanelDto panelToDelete = new PanelDto { Name = "panel", TeamName = "Team A", Creator = _admin };

        // Act
        _panelLogic.DeletePanelFromTeam(_admin, panelToDelete);
    }

    [TestMethod]
    [ExpectedException(typeof(PanelLogicException))]
    public void DeletePanelFromTeamTeamDoesNotExistThrowsException()
    {
        User admin = new User { Rol = "administrator" };
        PanelDto panelDto = new PanelDto
            { Name = "Panel A", TeamName = "NonExistingTeam", Description = "Panel description", Creator = admin };

        _panelLogic.DeletePanelFromTeam(admin, panelDto); // Debe lanzar excepción
    }
        
    [TestMethod]
    [ExpectedException(typeof(PanelLogicException))]
    public void CreatePanel_DuplicatePanelName_ThrowsException()
    {
        // Arrange
        PanelDto duplicatePanel = new PanelDto
        {
            Name = "panel", // Nombre duplicado
            Description = "Duplicate panel description",
            TeamName = "Team A",
            Creator = _admin
        };

        // Act
        _panelLogic.CreatePanelToTeam(duplicatePanel, _admin);
    }

    [TestMethod]
    public void GetAllPanelsForUserDto_AdminUser_ReturnsAllPanels()
    {
        // Act
        List<PanelDto> panels = _panelLogic.GetAllPanelsForUserDto(_admin);

        // Assert
        Assert.IsNotNull(panels);
        Assert.AreEqual(1, panels.Count); // Ya que solo hay un panel creado en el Setup
    }

    [TestMethod]
    public void GetAllPanelsForUserDto_NonAdminUser_ReturnsUserPanels()
    {
        // Act
        List<PanelDto> panels = _panelLogic.GetAllPanelsForUserDto(_user);

        // Assert
        Assert.IsNotNull(panels);
        Assert.AreEqual(1, panels.Count);
    }

    [TestMethod]
    [ExpectedException(typeof(PanelLogicException))]
    public void CreatePanel_TeamDoesNotExist_ThrowsException()
    {
        PanelDto newPanel = new PanelDto
        {
            Name = "Panel NonExistingTeam",
            Description = "Panel description",
            TeamName = "NonExistingTeam",
            Creator = _admin
        };
        _panelLogic.CreatePanelToTeam(newPanel, _admin);
    }

    [TestMethod]
    public void GetPanel_ExistingPanel_ReturnsPanelDto()
    {
        PanelDto panelDto = _panelLogic.GetPanel("panel", "Team A");
        Assert.IsNotNull(panelDto);
        Assert.AreEqual("panel", panelDto.Name);
        Assert.AreEqual("Team A", panelDto.TeamName);
    }

    [TestMethod]
    [ExpectedException(typeof(PanelLogicException))]
    public void GetPanel_NonExistingPanel_ThrowsException()
    {
        _panelLogic.GetPanel("NonExistingPanel", "Team A");
    }
    
    [TestMethod]
    [ExpectedException(typeof(PanelLogicException))]
    public void CreatePanel_TeamNotFound_ThrowsException()
    {
        // Arrange
        PanelDto newPanel = new PanelDto { Name = "Panel X", TeamName = "NonExistentTeam", Creator = _admin };

        // Act
        _panelLogic.CreatePanelToTeam(newPanel, _admin);
    }
    
    [TestMethod]
    [ExpectedException(typeof(PanelLogicException))]
    public void CreatePanel_CreatorUserNotFound_ThrowsException()
    {
        // Arrange
        PanelDto newPanel = new PanelDto { Name = "Panel X", TeamName = "Team A" };
        User nonExistentUser = new User { EmailAddress = "nonexistent@domain.com" };

        // Act
        _panelLogic.CreatePanelToTeam(newPanel, nonExistentUser);
    }
    [TestMethod]
    [ExpectedException(typeof(PanelLogicException))]
    public void CreatePanel_UserWithoutPermissions_ThrowsException()
    {
        // Arrange
        PanelDto newPanel = new PanelDto { Name = "Panel X", TeamName = "Team A", Creator = _user2 };

        // Act
        _panelLogic.CreatePanelToTeam(newPanel, _user2);
    }
    
    [TestMethod]
    [ExpectedException(typeof(PanelLogicException))]
    public void ConvertToDomain_NullDto_ThrowsException()
    {
        _panelLogic.ConvertToDomain(null);
    }
    
    [TestMethod]
    [ExpectedException(typeof(PanelLogicException))]
    public void DeletePanel_PanelNotFound_ThrowsException()
    {
        // Arrange
        PanelDto nonExistentPanel = new PanelDto { Name = "NonExistentPanel", TeamName = "Team A" };

        // Act
        _panelLogic.DeletePanelFromTeam(_admin, nonExistentPanel);
    }
    
    [TestMethod]
    [ExpectedException(typeof(PanelLogicException))]
    public void DeletePanel_UserWithoutPermissions_ThrowsException()
    {
        // Arrange
        PanelDto panelToDelete = new PanelDto { Name = "panel", TeamName = "Team A", Creator = _admin };

        // Act
        _panelLogic.DeletePanelFromTeam(_user, panelToDelete);
    }
    
    [TestMethod]
    [ExpectedException(typeof(UnauthorizedAccessException))]
    public void ModifyPanels_UserWithoutPermissions_ThrowsException()
    {
        // Arrange
        PanelDto updatedPanel = new PanelDto 
        { 
            Name = "Updated Panel", 
            TeamName = "Team A", 
            Description = "Valid description"
        };

        // Act
        _panelLogic.ModifyPanels(updatedPanel, _user2, "Team A", "panel");
    }
    [TestMethod]
    [ExpectedException(typeof(PanelLogicException))]
    public void ModifyPanels_PanelNotFound_ThrowsException()
    {
        // Arrange
        PanelDto updatedPanel = new PanelDto { Name = "Updated Panel", TeamName = "Team A" };

        // Act
        _panelLogic.ModifyPanels(updatedPanel, _admin, "Team A", "NonExistentPanel");
    }

    /*[TestMethod]
    public void ModifyPanels_ValidUpdate_UpdatesPanel()
    {
        // Arrange
        PanelDto updatedPanel = new PanelDto { Name = "Updated Panel", TeamName = "Team A", Description = "New Description" };

        // Act
        _panelLogic.ModifyPanels(updatedPanel, _admin, "Team A", "panel");

        // Assert
        Panel modifiedPanel = _panelRepository.FindByParameter("Updated Panel");
        Assert.IsNotNull(modifiedPanel);
        Assert.AreEqual("Updated Panel", modifiedPanel.PanelName);
        Assert.AreEqual("New Description", modifiedPanel.PanelDescription);
    }*/
}