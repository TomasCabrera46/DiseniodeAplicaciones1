/*
using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Dtos;
using Repository;


namespace BusinessLogic.Test;

[TestClass]


public class PanelBusinessLogicTest
{
    private PanelRepositoryMemory _panelRepository;
    private TeamsRepositoryMemory _teamRepository;
    private UserRepositoryMemory _userRepository;
    private UsersBusinessLogic _usersLogic;
    private PanelBusinessLogic _panelLogic;
    private TeamsBusinessLogic _teamLogic;
    private BinBusinessLogic _binLogic;
    private BinRepositoryMemory _binRepository;


    [TestInitialize]
    public void Setup()
    {
        _panelRepository = new PanelRepositoryMemory();
        _teamRepository = new TeamsRepositoryMemory();
        _userRepository = new UserRepositoryMemory();
        _usersLogic = new UsersBusinessLogic(_userRepository);
        _binLogic = new BinBusinessLogic();
        _teamLogic = new TeamsBusinessLogic(_teamRepository, _usersLogic, _panelRepository);
        _panelLogic = new PanelBusinessLogic(_panelRepository, _usersLogic, _teamRepository, _teamLogic);
        _teamLogic = new TeamsBusinessLogic(_teamRepository, _usersLogic, _panelRepository);

    }
     
    
    [TestMethod]
    public void CreatePanelAdminUserCreatesPanel()
    {
        User admin = new User { Rol = "administrator" };
        TeamDto teamDto = new TeamDto { Name = "Team A", Description = "Team description", MaxUsers = 5 };
        List<string> members = new List<string> { "user1@example.com" };
        
        _teamLogic.CreateTeamToRepo(admin, teamDto, members);

        PanelDto panelDto = new PanelDto { Name = "Panel A", Description = "Panel description", TeamName = "Team A", Creator = admin };

        _panelLogic.CreatePanelToTeam(panelDto, admin);

        Panel panelCreated = _panelRepository.FindByParameter("Panel A");
        Assert.IsNotNull(panelCreated);
        Assert.AreEqual("Panel A", panelCreated.PanelName);
    }

    [TestMethod]
    [ExpectedException(typeof(PanelLogicException))]
    public void CreatePanelPanelNameAlreadyExistsThrowsException()
    {
        User admin = new User { Rol = "administrator" };
        TeamDto teamDto = new TeamDto { Name = "Team A", Description = "Team description", MaxUsers = 5 };
        List<string> members = new List<string> { "user1@example.com" };

        _teamLogic.CreateTeamToRepo(admin, teamDto, members);
        
        PanelDto panelDto = new PanelDto { Name = "Panel A", Description = "Panel description", TeamName = "Team A", Creator = admin };

        _panelLogic.CreatePanelToTeam(panelDto, admin);
        _panelLogic.CreatePanelToTeam(panelDto, admin); 
    }

    [TestMethod]
    public void GetPanelsForUserDtoUserWithPanelsReturnsPanels()
    {
        User admin = new User {Name="admin", LastName = "test", DateOfBirth = new DateTime(1990, 1, 1), Rol = "administrator", EmailAddress = "admin@example.com", Password = "aaaaSSSSS22222----"};
        UserDto user = new UserDto {Name = "UserDto", LastName = "test",  DateOfBirth = new DateTime(1990, 1, 1),Email = "user1@example.com", Rol = "user", Password = "aaaaaSSSSS22222----"};

        User userDom = _userRepository.Add(_usersLogic.ConvertDtoToDomain(user));

        TeamDto teamDto = new TeamDto { Name = "Team A", Description = "Team description", MaxUsers = 5 };
        PanelDto panelDto = new PanelDto { Name = "Panel A", TeamName = "Team A", Description = "Panel description", Creator = admin };

        _teamLogic.CreateTeamToRepo(admin, teamDto, new List<string> { user.Email });
        _panelLogic.CreatePanelToTeam(panelDto, admin);

        List<PanelDto> panels = _panelLogic.GetAllPanelsForUserDto(userDom);
        Assert.AreEqual(1, panels.Count);
    }
    

    [TestMethod]
    public void GetPanelExistingPanelReturnsPanel()
    {
        User admin = new User { Rol = "administrator" };
        TeamDto teamDto = new TeamDto { Name = "Team A", Description = "Team description", MaxUsers = 5 };
        PanelDto panelDto = new PanelDto { Name = "Panel A", TeamName = "Team A", Description = "Panel description", Creator = admin };
        List<string> members = new List<string> { "user1@example.com" };
        
        _teamLogic.CreateTeamToRepo(admin, teamDto, members);
        _panelLogic.CreatePanelToTeam(panelDto, admin);

        PanelDto panel = _panelLogic.GetPanel("Panel A", "Team A");
        Assert.IsNotNull(panel);
    }

    [TestMethod]
    public void DeletePanelFromTeamAdminUserDeletesPanel()
    {
        User admin = new User { Rol = "administrator" };
        TeamDto teamDto = new TeamDto { Name = "Team A", Description = "Team description", MaxUsers = 5 };
        PanelDto panelDto = new PanelDto { Name = "Panel A", TeamName = "Team A", Description = "Panel description", Creator = admin };
        List<string> members = new List<string> { "user1@example.com" };

        _teamLogic.CreateTeamToRepo(admin, teamDto, members);
        _panelLogic.CreatePanelToTeam(panelDto, admin);

        _panelLogic.DeletePanelFromTeam(admin,panelDto);

        Panel deletedPanel = _panelRepository.FindByParameter("Panel A");
        Assert.IsNull(deletedPanel);
    }

    [TestMethod]
    [ExpectedException(typeof(PanelLogicException))]
    public void DeletePanelFromTeamTeamDoesNotExistThrowsException()
    {
        User admin = new User { Rol = "administrator" };
        PanelDto panelDto = new PanelDto { Name = "Panel A", TeamName = "NonExistingTeam", Description = "Panel description", Creator = admin };

        _panelLogic.DeletePanelFromTeam(admin,panelDto);  // Debe lanzar excepción
    }

    [TestMethod]
    public void FindByTwoParametersValidParamsReturnsPanel()
    {
        User admin = new User { Rol = "administrator" };
        PanelDto panelDto = new PanelDto { Name = "Panel A", TeamName = "Team A", Description = "Panel description", Creator = admin };
        TeamDto teamDto = new TeamDto { Name = "Team A", Description = "Team description", MaxUsers = 5 };
        List<string> members = new List<string> { "user1@example.com" };
        _teamLogic.CreateTeamToRepo(admin, teamDto, members);

        _panelLogic.CreatePanelToTeam(panelDto, admin);

        Panel panel = _panelLogic.FindByTwoParameters("Team A", "Panel A");
        Assert.IsNotNull(panel);
    }

    [TestMethod]
    public void ModifyPanelsAdminUserModifiesPanel()
    {
        User admin = new User { Rol = "administrator" };
        PanelDto panelDto = new PanelDto { Name = "Panel A", TeamName = "Team A", Description = "Old description", Creator = admin };
        TeamDto teamDto = new TeamDto { Name = "Team A", Description = "Team description", MaxUsers = 5 };
        List<string> members = new List<string> { "user1@example.com" };
        _teamLogic.CreateTeamToRepo(admin, teamDto, members);
        
        _panelLogic.CreatePanelToTeam(panelDto, admin);

        PanelDto modifiedPanelDto = new PanelDto { Name = "Panel A", TeamName = "Team A", Description = "New description", Creator = admin };
        _panelLogic.ModifyPanels( modifiedPanelDto,admin,"Team A","Panel A");

        Panel modifiedPanel = _panelRepository.FindByParameter("Panel A");
        Assert.AreEqual("New description", modifiedPanel.PanelDescription);
    }

    [TestMethod]
    public void ConvertListToDtoConvertsDomainListToDtoList()
    {
        User admin = new User { Rol = "administrator" };
        Team teamDom = new Team { TeamName = "Team A", TeamDescription = "Team description", MaxUsers = 5 };
        Panel panel = new Panel { PanelName = "Panel A", PanelDescription = "description", PanelTeam = teamDom, CreatorUser = admin, ListPanelTask = new List<PanelTask>()};
        List<Panel> panelList = new List<Panel> { panel };

        List<PanelDto> panelDtoList = _panelLogic.ConvertListToDto(panelList);
        Assert.AreEqual(1, panelDtoList.Count);
        Assert.AreEqual("Panel A", panelDtoList[0].Name);
    }

    [TestMethod]
    public void ConvertToDomainConvertsPanelDtoToDomain()
    {
        User admin = new User { Rol = "administrator" };
        PanelDto panelDto = new PanelDto { Name = "Panel A", Description = "description", Creator = admin, TeamName = "Team A" };
        TeamDto teamDto = new TeamDto { Name = "Team A", Description = "Team description", MaxUsers = 5 };
        List<string> members = new List<string> { "user1@example.com" };
        _teamLogic.CreateTeamToRepo(admin, teamDto, members);
        
        Panel domainPanel = _panelLogic.ConvertToDomain(panelDto);

        Assert.AreEqual("Panel A", domainPanel.PanelName);
    }

    [TestMethod]
    public void ConvertToDtoConvertsPanelToDto()
    {
        User admin = new User { Rol = "administrator" };
        Team teamDom = new Team { TeamName = "Team A", TeamDescription = "Team description", MaxUsers = 5 };
        Panel panelDom = new Panel { PanelName = "Panel A", PanelTeam = teamDom, PanelDescription = "Old description", CreatorUser = admin };
        
        PanelDto panelDto = _panelLogic.ConvertToDto(panelDom);

        Assert.AreEqual("Panel A", panelDto.Name);
    }
}
*/
    
