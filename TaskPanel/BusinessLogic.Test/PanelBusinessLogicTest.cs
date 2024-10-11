using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Repository;


namespace BusinessLogic.Test;

[TestClass]


public class PanelBusinessLogicTest
{
    private PanelRepositoryMemory _panelRepository;
    private TeamsRepositoryMemory _teamRepository;
    private PanelBusinessLogic _panelLogic;
    private TeamsBusinessLogic _teamLogic;

    [TestInitialize]
    public void Setup()
    {
        _panelRepository = new PanelRepositoryMemory();
        _teamRepository = new TeamsRepositoryMemory();
        var userRepository = new UserRepositoryMemory();
        var userBuisnessLogic = new UsersBusinessLogic(userRepository);
        _teamLogic = new TeamsBusinessLogic(_teamRepository, userBuisnessLogic);
        //_panelLogic = new PanelBusinessLogic(_panelRepository,userBuisnessLogic,_teamRepository);
    }
    [TestMethod]
    public void CreatePanelToTeamCorrectlyAddsPanel()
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
        User admin = UserRepositoryMemory.userPreLoad[0];
        Team team = TeamsRepositoryMemory.teamPreLoad[0];
        User test = _teamLogic.AddUserToTeam(user, admin, team);
        User userTeam = team.ListUser[1];
        string panelName = "New Panel";
        string panelDescription = "Description Panel";
        List<PanelTask> panelsTask = new List<PanelTask>();
        Panel panel = new Panel(panelName, panelDescription, userTeam, team,panelsTask);


        //_panelLogic.CreatePanelToTeam(panel, user, team);

        Assert.IsTrue(team.ListPanel.Any(p => p.PanelName == panelName));
    }


    [TestMethod]
    public void CreatePanelToTeamWhenUserNotBelongToTheTeamThrowsException()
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
        User admin = UserRepositoryMemory.userPreLoad[0];
        Team team = TeamsRepositoryMemory.teamPreLoad[0];
        User userTeam = team.ListUser[1];
        string panelName = "Nuevo Panel";
        string panelDescription = "Descripción del Panel";
        List<PanelTask> panelsTask = new List<PanelTask>();

        Panel panel = new Panel(panelName, panelDescription, userTeam, team,panelsTask);



        //Assert.ThrowsException<UserLogicException>(() => { _panelLogic.CreatePanelToTeam(panel, user, team); });
    }

    [TestMethod]
    public void CreatePanelToTeamWithTheSameNameThrowsException()
    {
        User user = new User()
        {
            EmailAddress = "useruser@gmail.com",
            Name = "UserUser",
            LastName = "LastName",
            Password = "Gg8-ttttt",
            DateOfBirth = new DateTime(1990, 1, 1),
            Rol = "user"
        };
        User admin = UserRepositoryMemory.userPreLoad[0];
        Team team = TeamsRepositoryMemory.teamPreLoad[0];
        User test = _teamLogic.AddUserToTeam(user, admin, team);
        User userTeam = team.ListUser[1];
        string panelName = "New Panel";
        string panelDescription = "Description Panel";
        List<PanelTask> panelsTask = new List<PanelTask>();
        Panel panel = new Panel(panelName, panelDescription, userTeam, team,panelsTask);
        string panelSameName = "New Panel";
        string panelSameDescription = "Description Panel";
        Panel panelSame = new Panel(panelSameName, panelSameDescription, userTeam, team,panelsTask);


        //Assert.ThrowsException<PanelLogicException>(() => { _panelLogic.CreatePanelToTeam(panelSame, user, team); });
    }

   
    
    //Hasta crear panel


    [TestMethod]
    public void DeletePanelFromTeamCreatorUserShouldDeletePanel()
    {
        Team team = new Team { TeamName = "Test", ListPanel = new List<Panel>() };
        User creatorUser = new User { Name = "Creator User", Rol = "Administrator" };
        Panel panel = new Panel { CreatorUser = creatorUser };
        bool permanent = false;
        team.ListPanel.Add(panel);


        _panelLogic.DeletePanelFromTeam(panel, creatorUser,permanent);

        Assert.IsFalse(team.ListPanel.Contains(panel));

    }

    [TestMethod]
    public void DeletePanelFromTeamAdminUserShouldDeletePanel()
    {
        var team = new Team { TeamName = "Test", ListPanel = new List<Panel>() };
        User creatorUser = new User { Name = "Creator User", Rol = "User" };
        User admin = UserRepositoryMemory.userPreLoad[0];
        var panel = new Panel { CreatorUser = creatorUser };
        bool permanent = false;

        team.ListPanel.Add(panel);


        _panelLogic.DeletePanelFromTeam(panel, admin, permanent);

        Assert.IsFalse(team.ListPanel.Contains(panel));

    }


    [TestMethod]
    [ExpectedException(typeof(PanelLogicException))]
    public void DeletePanelFromTeam_PanelNotInTeam_ShouldThrowException()
    {
        var team = new Team { ListPanel = new List<Panel>() };
        User creatorUser = UserRepositoryMemory.userPreLoad[0];
        var panel = new Panel { CreatorUser = creatorUser }; 
        bool permanent = false;

        _panelLogic.DeletePanelFromTeam(panel, creatorUser, permanent);

        Assert.ThrowsException<PanelLogicException>(
            () => { _panelLogic.DeletePanelFromTeam(panel, creatorUser, permanent); });

    }


    [TestMethod]
    public void DeletePanelFromTeamUnauthorizedUserShouldThrowException()
    {
        var team = new Team { ListPanel = new List<Panel>() };
        User creatorUser = UserRepositoryMemory.userPreLoad[0];
        User unAuthorizedUser = UserRepositoryMemory.userPreLoad[1];
        var panel = new Panel { CreatorUser = creatorUser };
        bool permanent = false;

        team.ListPanel.Add(panel);


        Assert.ThrowsException<UserLogicException>(() =>
        {
            _panelLogic.DeletePanelFromTeam(panel, unAuthorizedUser, permanent);
        });
    }

    //Hasta aca eliminar panel

    /*
    [TestMethod]
    public void ModifyPanelsCorrectModificationUpdatesPanelSuccessfully()
    {
        Team team = TeamsRepositoryMemory.teamPreLoad[0];
        User admin = UserRepositoryMemory.userPreLoad[0];

        Team newTeam = new Team
            { TeamName = "Test", TeamDescription = "TestTest", MaxUsers = 3, ListUser = new List<User> { new User() } };

        Panel panel = new Panel { PanelName = "Old Name", PanelDescription = "Old Description", PanelTeam = team };
        User userRequestingChange = team.ListUser[0];

        _panelLogic.CreatePanelToTeam(panel, userRequestingChange, team);
        _teamLogic.CreateTeamToRepo(admin, newTeam);
        
        
        _panelLogic.ModifyPanels(panel, "New Name", "New Description", newTeam, userRequestingChange);

        Assert.AreEqual("New Name", panel.PanelName);

        Assert.AreEqual("New Description", panel.PanelDescription);

        Assert.AreEqual(newTeam, panel.PanelTeam);
    }*/



    [TestMethod]
    [ExpectedException(typeof(PanelLogicException))]
    public void ModifyPanels_UserNotInNewTeam_ThrowsPanelException()
    {
        Team team = TeamsRepositoryMemory.teamPreLoad[0];
        Panel panel = new Panel { PanelName = "Old Name", PanelDescription = "Old Description", PanelTeam = team };
        User userRequestingChange = new User();


        _panelLogic.ModifyPanels(panel, "New Name", "New Description", team, userRequestingChange);

        Assert.ThrowsException<PanelLogicException>(() =>
        {
            _panelLogic.ModifyPanels(panel, "New Name", "New Description", team, userRequestingChange);
        });

    }



    [TestMethod]
    public void ModifyPanelsNullNameDoesNotChangePanelName()
    {
        Team team = TeamsRepositoryMemory.teamPreLoad[0];
        User userRequestingChange = team.ListUser[0];
        Panel panel = new Panel { PanelName = "Old Name", PanelDescription = "Old Description", PanelTeam = team };




        _panelLogic.ModifyPanels(panel, null, "New Description", team, userRequestingChange);

        Assert.AreEqual("Old Name", panel.PanelName); 
        Assert.AreEqual("New Description", panel.PanelDescription); 
        Assert.AreEqual(team, panel.PanelTeam); 


    }

    [TestMethod]
    public void ModifyPanelsNullDescriptionDoesNotChangePanelDescription()
    {
        Team team = TeamsRepositoryMemory.teamPreLoad[0];
        User userRequestingChange = team.ListUser[0];
        Panel panel = new Panel { PanelName = "Old Name", PanelDescription = "Old Description", PanelTeam = team };




        _panelLogic.ModifyPanels(panel, "New Name New Name", null, team, userRequestingChange);

        Assert.AreEqual("New Name New Name", panel.PanelName);
        Assert.AreEqual("Old Description", panel.PanelDescription);
        Assert.AreEqual(team, panel.PanelTeam);

    }

    [TestMethod]
    public void ModifyPanels_NullTeam_DoesNotChangePanelDescription()
    {
        Team team = TeamsRepositoryMemory.teamPreLoad[0];
        User userRequestingChange = team.ListUser[0];
        Panel panel = new Panel { PanelName = "Old Name", PanelDescription = "Old Description", PanelTeam = team };




        _panelLogic.ModifyPanels(panel, "New Name", "New Description", null, userRequestingChange);

        Assert.AreEqual("New Name", panel.PanelName);
        Assert.AreEqual("New Description", panel.PanelDescription);
        Assert.AreEqual(team, panel.PanelTeam);

    }


    [TestMethod]
    public void ModifyPanelsNullAllVariablesDoesNotChangePanelDescription()
    {
        Team team = TeamsRepositoryMemory.teamPreLoad[0];
        User userRequestingChange = team.ListUser[0];
        Panel panel = new Panel { PanelName = "Old Name", PanelDescription = "Old Description", PanelTeam = team };




        _panelLogic.ModifyPanels(panel, null, null, null, userRequestingChange);

        Assert.AreEqual("Old Name", panel.PanelName);
        Assert.AreEqual("Old Description", panel.PanelDescription);
        Assert.AreEqual(team, panel.PanelTeam);

    }

    [TestMethod]
    public void ModifyPanelsDuplicatePanelNameInTeamThrowsPanelLogicException()
    {
       
        
        Team team = TeamsRepositoryMemory.teamPreLoad[0];
        User admin = UserRepositoryMemory.userPreLoad[0];
        

        Panel panel = new Panel { PanelName = "SameName", PanelDescription = "SameName", PanelTeam = team };
        User userRequestingChange = team.ListUser[0];
        
        //_panelLogic.CreatePanelToTeam(panel, userRequestingChange, team);

        
        
        Assert.ThrowsException<PanelLogicException>(() =>
        {
            _panelLogic.ModifyPanels(panel, "samename", "New Description", team, userRequestingChange);
        });

    }
    
}
