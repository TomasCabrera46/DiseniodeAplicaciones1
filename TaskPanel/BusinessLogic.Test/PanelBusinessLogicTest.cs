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
    private SqlContext _context;
    private BinBusinessLogic _binLogic;
    private BinRepositoryMemory _binRepository;

    private User _admin;
    private User _user;
    private User _user2;
    private PanelDto _panel;
    private PanelDto _panelH;
    private PanelDto _panel2;
    private PanelDto _panel3;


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

        _userRepository.Add(_admin);
        _userRepository.Add(_user);
        _userRepository.Add(_user2);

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
            Name = "Panel X",
            Team = new TeamDto { Name = "Team A" },
            Creator = _admin,
            Description = "description",
            TeamName = "Team A"
        };
        
        _panelH = new PanelDto
        {
            Name = "Panel H",
            Team = new TeamDto { Name = "Team A" },
            Creator = _admin,
            Description = "description H",
            TeamName = "Team A"
        };
        
        _panel2 = new PanelDto
        {
            Name = "Panel Y",
            Team = new TeamDto { Name = "Team A" },
            Creator = _user,
            Description = "description",
            TeamName = "Team A"
        };
        
        _panel3 = new PanelDto
        {
            Name = "Panel Z",
            Team = new TeamDto { Name = "Team A" },
            Description = "Panel description",
            TeamName = "Team A",
            Creator = _user2
        };
        
        
        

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
        _panelLogic.CreatePanelToTeam(_panel, _admin);
        
        Panel panelCreated = _panelRepository.FindByParameter("Panel X");
        Assert.IsNotNull(panelCreated);
        Assert.AreEqual("Panel X", panelCreated.PanelName);
        Assert.AreEqual(_admin.Id, panelCreated.CreatorUser.Id);
    }

    [TestMethod]
    public void CreatePanel_NonAdminUserInTeam_CreatesPanel()
    {
       _panelLogic.CreatePanelToTeam(_panel2, _user);

        Panel panelCreated = _panelRepository.FindByParameter("Panel Y");
        Assert.IsNotNull(panelCreated);
        Assert.AreEqual("Panel Y", panelCreated.PanelName);
        Assert.AreEqual(_user.Id, panelCreated.CreatorUser.Id);
    }

    [TestMethod]
    [ExpectedException(typeof(PanelLogicException))]
    public void CreatePanel_NonAdminUserNotInTeam_ThrowsException()
    {
        _panelLogic.CreatePanelToTeam(_panel3, _user2);
    }

    [TestMethod]
    public void DeletePanel_AdminUser_DeletesPanel()
    {
        _panelLogic.CreatePanelToTeam(_panel, _admin);
        _panelLogic.DeletePanelFromTeam(_admin, _panel);
        Panel panelDeleted = _panelRepository.FindByParameter("Panel X");
        Assert.IsNull(panelDeleted);
    }

    [TestMethod]
    [ExpectedException(typeof(PanelLogicException))]
    public void DeletePanel_WithTasks_ThrowsException()
    {
        _panelLogic.CreatePanelToTeam(_panel, _admin);
        Panel panel = _panelRepository.FindByParameter("Panel X");
        PanelTask task = new PanelTask { TaskTitle = "Task 1", Panel = panel };
        _taskRepository.Add(task);
        PanelDto panelToDelete = new PanelDto { Name = "Panel X", TeamName = "Team A", Creator = _admin };
        _panelLogic.DeletePanelFromTeam(_admin, panelToDelete);
    }

    [TestMethod]
    [ExpectedException(typeof(PanelLogicException))]
    public void DeletePanelFromTeamTeamDoesNotExistThrowsException()
    {
        PanelDto panelDto = new PanelDto
            { Name = "Panel A", TeamName = "NonExistingTeam", Description = "Panel description", Creator = _admin };

        _panelLogic.DeletePanelFromTeam(_admin, panelDto);
    }
        
    [TestMethod]
    [ExpectedException(typeof(PanelLogicException))]
    public void CreatePanel_DuplicatePanelName_ThrowsException()
    {
        _panelLogic.CreatePanelToTeam(_panel, _admin);
        PanelDto duplicatePanel = new PanelDto
        {
            Name = "Panel X",
            Description = "Duplicate panel description",
            TeamName = "Team A",
            Creator = _admin
        };
        
        _panelLogic.CreatePanelToTeam(duplicatePanel, _admin);
    }

    [TestMethod]
    public void GetAllPanelsForUserDto_AdminUser_ReturnsAllPanels()
    {
        _panelLogic.CreatePanelToTeam(_panel, _admin);
        _panelLogic.CreatePanelToTeam(_panelH, _admin);
        List<PanelDto> panels = _panelLogic.GetAllPanelsForUserDto(_admin);
        
        Assert.IsNotNull(panels);
        Assert.AreEqual(2, panels.Count);
    }

    [TestMethod]
    public void GetAllPanelsForUserDto_NonAdminUser_ReturnsUserPanels()
    {
        _panelLogic.CreatePanelToTeam(_panel2, _user);
        List<PanelDto> panels = _panelLogic.GetAllPanelsForUserDto(_user);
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
        _panelLogic.CreatePanelToTeam(_panel, _admin);
        PanelDto panelDto = _panelLogic.GetPanel("Panel X", "Team A");
        Assert.IsNotNull(panelDto);
        Assert.AreEqual("Panel X", panelDto.Name);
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
        PanelDto newPanel = new PanelDto { Name = "Panel X", TeamName = "NonExistentTeam", Creator = _admin };
        _panelLogic.CreatePanelToTeam(newPanel, _admin);
    }
    
    [TestMethod]
    [ExpectedException(typeof(PanelLogicException))]
    public void CreatePanel_CreatorUserNotFound_ThrowsException()
    {
        PanelDto newPanel = new PanelDto { Name = "Panel X", TeamName = "Team A" };
        User nonExistentUser = new User { EmailAddress = "nonexistent@domain.com" };

        _panelLogic.CreatePanelToTeam(newPanel, nonExistentUser);
    }
    [TestMethod]
    [ExpectedException(typeof(PanelLogicException))]
    public void CreatePanel_UserWithoutPermissions_ThrowsException()
    {
        PanelDto newPanel = new PanelDto { Name = "Panel X", TeamName = "Team A", Creator = _user2 };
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
        PanelDto nonExistentPanel = new PanelDto { Name = "NonExistentPanel", TeamName = "Team A" };
        _panelLogic.DeletePanelFromTeam(_admin, nonExistentPanel);
    }
    
    [TestMethod]
    [ExpectedException(typeof(PanelLogicException))]
    public void DeletePanel_UserWithoutPermissions_ThrowsException()
    {
        PanelDto panelToDelete = new PanelDto { Name = "panel", TeamName = "Team A", Creator = _admin };
        _panelLogic.DeletePanelFromTeam(_user, panelToDelete);
    }
    
    [TestMethod]
    [ExpectedException(typeof(UnauthorizedAccessException))]
    public void ModifyPanels_UserWithoutPermissions_ThrowsException()
    {
        PanelDto updatedPanel = new PanelDto 
        { 
            Name = "Updated Panel", 
            TeamName = "Team A", 
            Description = "Valid description"
        };
        _panelLogic.ModifyPanels(updatedPanel, _user2, "Team A", "panel");
    }
    [TestMethod]
    [ExpectedException(typeof(PanelLogicException))]
    public void ModifyPanels_PanelNotFound_ThrowsException()
    {
        PanelDto updatedPanel = new PanelDto { Name = "Updated Panel", TeamName = "Team A" };
        _panelLogic.ModifyPanels(updatedPanel, _admin, "Team A", "NonExistentPanel");
    }
}