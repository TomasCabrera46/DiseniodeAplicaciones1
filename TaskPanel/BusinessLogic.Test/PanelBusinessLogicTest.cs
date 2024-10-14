/*using BusinessLogic.ExceptionBusinessLogic;
using Domain;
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
        _teamLogic = new TeamsBusinessLogic(_teamRepository, _usersLogic, _panelLogic, _panelLogic);
        _panelLogic = new PanelBusinessLogic(_panelRepository, _usersLogic, _teamRepository, _teamLogic);
        _teamLogic = new TeamsBusinessLogic(_teamRepository, _usersLogic, _panelLogic);

    }
    /*  [TestMethod]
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


          _panelLogic.CreatePanelToTeam(panel, user, team);

          Assert.IsTrue(team.ListPanel.Any(p => p.PanelName == panelName));
      }
  #1#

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
        
        User usernotinteam = new User()
        {
            EmailAddress = "usernotinteam@gmail.com",
            Name = "User",
            LastName = "LastName",
            Password = "Gg8-ttttt",
            DateOfBirth = new DateTime(1990, 1, 1),
            Rol = "user"
        };
        User admin = new User{Name = "Admin", Rol = "administrator"};
        var team = new Team { TeamName = "Team A",TeamDescription = "description", MaxUsers = 5,ListUser = {user}};
        User userTeam = team.ListUser[0];
        string panelName = "Nuevo Panel";
        string panelDescription = "Descripción del Panel";
        List<PanelTask> panelsTask = new List<PanelTask>();

        Panel panel = new Panel(panelName, panelDescription, userTeam, team, panelsTask);



        //Assert.ThrowsException<UserLogicException>(() => { _panelLogic.CreatePanelToTeam(panel, usernotinteam, team); });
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
        User admin = new User{Name = "Admin", Rol = "administrator"};
        var team = new Team { TeamName = "Team A",TeamDescription = "description", MaxUsers = 5,ListUser = {user}};
        User test = _teamLogic.AddUserToTeam(user, admin, team);
        User userTeam = team.ListUser[1];
        string panelName = "New Panel";
        string panelDescription = "Description Panel";
        List<PanelTask> panelsTask = new List<PanelTask>();
        Panel panel = new Panel(panelName, panelDescription, userTeam, team, panelsTask);
        string panelSameName = "New Panel";
        string panelSameDescription = "Description Panel";
        Panel panelSame = new Panel(panelSameName, panelSameDescription, userTeam, team, panelsTask);


        //Assert.ThrowsException<PanelLogicException>(() => { _panelLogic.CreatePanelToTeam(panelSame, user, team); });
    }



    //Hasta crear panel


    [TestMethod]
    public void DeletePanelFromTeam_PanelDeletedByCreator_ShouldDeletePanel()
    {
        var user = new User { Name = "Creador", Rol = "user", BinUser = new Bin(10) };
        var team = new Team { TeamName = "Test", MaxUsers = 10, ListPanel = new List<Panel>() };
        var panelToDelete = new Panel { CreatorUser = user };
        _teamRepository.Add(team);
        team.ListPanel.Add(panelToDelete);


        /*string result = _panelLogic.DeletePanelFromTeam(panelToDelete, user, false);

        Assert.IsFalse(team.ListPanel.Contains(panelToDelete), "El panel debería haber sido eliminado del equipo.");
        Assert.AreEqual(string.Empty, result, "No debería haber un mensaje de error.");#1#
    }


    [TestMethod]
    public void DeletePanelFromTeam_PanelDeletedByAdmin_ShouldDeletePanel()
    {
        var user = new User { Name = "Creador", Rol = "administrator", BinUser = new Bin(10) };
        var team = new Team { TeamName = "Test", MaxUsers = 10, ListPanel = new List<Panel>() };
        var panelToDelete = new Panel { CreatorUser = new User { Name = "Creador" } };
        _teamRepository.Add(team);
        team.ListPanel.Add(panelToDelete);

        /*string result = _panelLogic.DeletePanelFromTeam(panelToDelete, user, false);

        Assert.IsFalse(team.ListPanel.Contains(panelToDelete), "El panel debería haber sido eliminado del equipo.");
        #1#
        //Assert.AreEqual(string.Empty, result, "No debería haber un mensaje de error.");
    }



    [TestMethod]
    public void DeletePanelFromTeam_UserWithoutPermission_ShouldReturnError()
    {
        var user = new User { Name = "User", Rol = "user", BinUser = new Bin(10) };
        var team = new Team { TeamName = "Test", MaxUsers = 10, ListPanel = new List<Panel>() };
        var panelToDelete = new Panel { CreatorUser = new User { Name = "Creator" } };
        _teamRepository.Add(team);
        team.ListPanel.Add(panelToDelete);


        
        /*string result = _panelLogic.DeletePanelFromTeam(panelToDelete, user, false);

        Assert.IsTrue(team.ListPanel.Contains(panelToDelete), "El panel no debería haber sido eliminado.");
        #1#
        //Assert.AreEqual("Solo el creador del panel o un administrador del sistema pueden eliminar este panel.", result);
    }



    [TestMethod]
    public void DeletePanelFromTeam_UserWithoutPermissionTryingPermanentDelete_ShouldReturnError()
    {
        var user = new User { Name = "User", Rol = "user", BinUser = new Bin(10) };
        var team = new Team { TeamName = "Test", MaxUsers = 10, ListPanel = new List<Panel>() };
        var panelToDelete = new Panel { CreatorUser = new User { Name = "Creator" } };
        _teamRepository.Add(team);
        team.ListPanel.Add(panelToDelete);


        /*string result = _panelLogic.DeletePanelFromTeam(panelToDelete, user, true);  

        Assert.IsTrue(team.ListPanel.Contains(panelToDelete), "El panel no debería haber sido eliminado.");
        Assert.AreEqual("Solo el creador del panel o un administrador del sistema pueden eliminar este panel.", result);
    #1#
    }

    [TestMethod]
    public void DeletePanelFromTeam_BinFull_ShouldReturnCapacityError()
    {
        var user = new User { Name = "User", Rol = "user", BinUser = new Bin(10) };
        var team = new Team { TeamName = "Test", MaxUsers = 10, ListPanel = new List<Panel>() };
        var panelToDelete = new Panel { CreatorUser = user };
        for (int i = 0; i < 10; i++)
        {
            var panel = new Panel { CreatorUser = user, PanelName = $"Panel {i + 1}" };
            //_binLogic.AddPanelToBin(panel, user);
        }

        _teamRepository.Add(team);
        team.ListPanel.Add(panelToDelete);


        //string result = _panelLogic.DeletePanelFromTeam(panelToDelete, user, false);

        Assert.IsTrue(team.ListPanel.Contains(panelToDelete), "El panel no debería haber sido eliminado.");
        //Assert.AreEqual("You cannot delete this panel, the capacity is full", result);
    }

    [TestMethod]
    public void DeletePanelFromTeam_PermanentDelete_ShouldDeleteEvenIfBinFull()
    {
        var user = new User { Name = "User", Rol = "user", BinUser = new Bin(10) };
        var team = new Team { TeamName = "Test", MaxUsers = 10, ListPanel = new List<Panel>() };
        var panelToDelete = new Panel { CreatorUser = user };
        for (int i = 0; i < 10; i++)
        {
            var panel = new Panel { CreatorUser = user, PanelName = $"Panel {i + 1}" };
            //user.BinUser.AddPanel(panel);
        }

        _teamRepository.Add(team);
        team.ListPanel.Add(panelToDelete);

        /*string result = _panelLogic.DeletePanelFromTeam(panelToDelete, user, true); 
        
        Assert.IsFalse(team.ListPanel.Contains(panelToDelete), "El panel debería haber sido eliminado permanentemente.");
        Assert.AreEqual(string.Empty, result, "No debería haber un mensaje de error.");
    #1#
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
    }#1#


/*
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

        _panelLogic.CreatePanelToTeam(panel, userRequestingChange, team);



        Assert.ThrowsException<PanelLogicException>(() =>
        {
            _panelLogic.ModifyPanels(panel, "samename", "New Description", team, userRequestingChange);
        });

    }#1#

}
#1#
}*/