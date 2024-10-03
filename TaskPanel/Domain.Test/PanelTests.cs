using BusinessLogic;
using Repository;

namespace Domain.Test;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Domain;
using ExceptionsDomain;

[TestClass]

public class PanelTests 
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
    [TestMethod]

    public void CreatePanel()
    {
        string namePanelExpected = "PanelGTI";
        string descriptionPanelExpected = "PanelDescription";
        User creatorUser = new User();
        Team panelTeam = new Team();
        Panel panel = new Panel();
        panel.PanelName = namePanelExpected;
        panel.PanelDescription = descriptionPanelExpected;
        Assert.AreEqual(namePanelExpected, panel.PanelName);
        Assert.AreEqual(descriptionPanelExpected, panel.PanelDescription);
    }
    
    [TestMethod]
    public void CreatePanelWithName()
    {
        Panel panel = new Panel();
        var nameExpected = "PanelName";
        panel.PanelName = nameExpected;
        Assert.AreEqual(nameExpected, panel.PanelName);
    }
    
    [TestMethod]
    [ExpectedException(typeof(PanelException))]
    public void PanelNameEmptyException()
    {
        string nameExpected = "";
        Panel panel = new Panel();
        panel.PanelName = nameExpected;
        Assert.ThrowsException<PanelException>((Action)(() => panel.PanelName = nameExpected));
    }
    
    [TestMethod]
    [ExpectedException(typeof(PanelException))]
    public void PanelNameNullException()
    {
        string nameExpected = null;
        Panel panel = new Panel();
        panel.PanelName = nameExpected;
        Assert.ThrowsException<PanelException>((() => panel.PanelName = nameExpected));

    }
    
    [TestMethod]
    public void CreatePanelWithDescription()
    {
        Panel panel = new Panel();
        var descriptionExpected = "Panel description not too long";
        panel.PanelDescription = descriptionExpected;
        Assert.AreEqual(descriptionExpected, panel.PanelDescription);
    }
    
    [TestMethod]
    [ExpectedException(typeof(PanelException))]
    public void PanelDescriptionEmptyException()
    {
        string descriptionExpected = "";
        Panel panel = new Panel();
        panel.PanelDescription = descriptionExpected;
        Assert.ThrowsException<PanelException>((Action)(() => panel.PanelDescription = descriptionExpected));
    }
    
    [TestMethod]
    [ExpectedException(typeof(PanelException))]
    public void PanelDescriptionNullException()
    {
        string descriptionExpected = null;
        Panel panel = new Panel();
        panel.PanelDescription = descriptionExpected;
        Assert.ThrowsException<PanelException>((() => panel.PanelDescription = descriptionExpected));
    }
    
    /*[TestMethod]
    public void CreatePanelWithCreatorUser()
    {
        Team team = TeamsRepositoryMemory.teamPreLoad[0];
        User creatorUserExpected = new User();
        User admin = new User ("Tomas", "Dartayete", "tomsondartayete@gmail.com", new DateTime(2003, 1, 1), "Td8-ttttt", "Administrator");
        _teamLogic.AddUserToTeam(creatorUserExpected,admin,team);
        Panel panel = new Panel("Panel", "Panel Description", creatorUserExpected, team);;
        panel.CreatorUser = creatorUserExpected;
        Assert.AreEqual(creatorUserExpected, panel.CreatorUser);
    }
    
    [TestMethod]
    [ExpectedException(typeof(PanelException))]
    public void PanelCreatorUserNullException()
    {
        Panel panel = new Panel("Test Panel", "Test Description", null, new Team());
        Assert.ThrowsException<PanelException>(() => panel.CreatorUser = null);
    }
    
    [TestMethod]
    public void CreatePanelWithTeam()
    {
        Team team = TeamsRepositoryMemory.teamPreLoad[0];
        User creatorUserExpected = new User();
        User admin = new User ("Tomas", "Dartayete", "tomsondartayete@gmail.com", new DateTime(2003, 1, 1), "Td8-ttttt", "Administrator");
        teamPanel.AddUser(creatorUserExpected,admin);
        Panel panel = new Panel("Panel", "Panel Description", creatorUserExpected, teamPanel);;
        panel.PanelTeam = teamPanel;
        Assert.AreEqual(teamPanel, panel.PanelTeam);
    }
    
    [TestMethod]
    [ExpectedException(typeof(PanelException))]
    public void PanelTeamNullException()
    {
        User user = new User ("Name", "Lastname", "email@example.com", new DateTime(1990, 1, 1), "Gg8-ttttt", "User");
        Panel panel = new Panel("Test Panel", "Test Description", user, null);
        Assert.ThrowsException<PanelException>(() => panel.PanelTeam = null);
    }
    
    [TestMethod]
    [ExpectedException(typeof(PanelException))]
    public void CreatorUserNotInTeamException()
    {
        // Crear usuario y equipo
        User creatorUser = new User ("Name", "Lastname", "email@example.com", new DateTime(1990, 1, 1), "Gg8-ttttt", "User");;
        Team newTeam = new Team();
        
        // El usuario no es miembro del equipo, debería lanzar una excepción
        Panel panel = new Panel("Test Panel", "Test Description", creatorUser, newTeam);
    }
    [TestMethod]
    //[ExpectedException(typeof(PanelException))]
    public void PanelWithValidTeamAndCreatorUser()
    {
        // Crear usuario y equipo, y agregar el usuario al equipo
        User creatorUser = new User ("Name", "Lastname", "email@example.com", new DateTime(1990, 1, 1), "Gg8-ttttt", "User");
        User admin = new User ("Toams", "Dartayete", "tomsondartayete@gmail.com", new DateTime(2003, 1, 1), "Td8-ttttt", "Administrator");
        Team team = TeamsRepositoryMemory.teamPreLoad[0];
        team.AddUser(creatorUser, admin);

        // El usuario creador es miembro del equipo, el panel se debe crear sin problemas
        Panel panel = new Panel("Valid Panel", "Valid Description", creatorUser, team);
        
        Assert.AreEqual(creatorUser, panel.CreatorUser);
        Assert.AreEqual(team, panel.PanelTeam);
    }
    
    [TestMethod]
    [ExpectedException(typeof(PanelException))]
    public void WhenCreatorUserNotInTeamException()
    {
        // Crear usuario y equipo, y agregar el usuario al equipo
        User creatorUser = new User ("Name", "Lastname", "email@example.com", new DateTime(1990, 1, 1), "Gg8-ttttt", "User");
        User admin = new User ("Toams", "Dartayete", "tomsondartayete@gmail.com", new DateTime(2003, 1, 1), "Td8-ttttt", "Administrator");
        Team team = TeamsRepositoryMemory.teamPreLoad[0];
        team.AddUser(creatorUser, admin);

        // Crear otro usuario que no esté en el equipo
        User invalidUser = new User ("Carlos", "Torres", "Torresemail@example.com", new DateTime(1999, 1, 1), "Torres8-5t", "User");

        // El panel se crea correctamente con un usuario válido
        Panel panel = new Panel("Valid Panel", "Valid Description", creatorUser, team);

        // Intentar cambiar a un usuario que no pertenece al equipo debe lanzar excepción
        panel.CreatorUser = invalidUser;
    }
    
    [TestMethod]
    //[ExpectedException(typeof(PanelException))]
    public void ModifyPanel_SuccessfullyModifiesProperties()
    {
        // Arrange
        var originalUser = new User ("Juan", "Perez" , "juanPerez@gmail.com", new DateTime(1990, 1, 1), "Gg8-ttttt", "User");
        var newUser = new User  ("Tomas", "Dartayete" , "tomasDartayete@gmail.com", new DateTime(1990, 1, 1), "Gg8-ttttt", "User");
        User admin = new User ("Toams", "Dartayete", "tomsondartayete@gmail.com", new DateTime(2003, 1, 1), "Td8-ttttt", "Administrator");
        Team team = TeamsRepositoryMemory.teamPreLoad[0];
        _teamLogic.AddUserToTeam(originalUser, admin,team);
        var newTeam = new Team("ObliTests2", new DateTime(2024,6,2 ),"NotworkingProgress", 10);
        _teamLogic.AddUserToTeam(newUser, admin,newTeam);

        var panel = new Panel("Initial Panel", "Initial Description", originalUser, originalTeam);

        // Act
        panel.ModifyPanels("Updated Panel", "Updated Description", newUser, newTeam);

        // Assert
        Assert.AreEqual("Updated Panel", panel.PanelName);
        Assert.AreEqual("Updated Description", panel.PanelDescription);
        Assert.AreEqual(newUser, panel.CreatorUser);
        Assert.AreEqual(newTeam, panel.PanelTeam);

    }
    
    [TestMethod]
    //[ExpectedException(typeof(PanelException))]
    public void ModifyPanel_OnlyModifyNameAndDescription()
    {
        // Arrange
        var originalUser = new User ("Juan", "Perez" , "juanPerez@gmail.com", new DateTime(1990, 1, 1), "Gg8-ttttt", "User");
        User admin = new User ("Toams", "Dartayete", "tomsondartayete@gmail.com", new DateTime(2003, 1, 1), "Td8-ttttt", "Administrator");
        Team team = TeamsRepositoryMemory.teamPreLoad[0];
        originalTeam.AddUser(originalUser, admin);

        var panel = new Panel("Initial Panel", "Initial Description", originalUser, originalTeam);

        // Act
        panel.ModifyPanels("New Panel Name", "New Description", originalUser, originalTeam);

        // Assert
        Assert.AreEqual("New Panel Name", panel.PanelName);
        Assert.AreEqual("New Description", panel.PanelDescription);
        Assert.AreEqual(originalUser, panel.CreatorUser);  // Should not change
        Assert.AreEqual(originalTeam, panel.PanelTeam);    // Should not change
    }
    [TestMethod]
    [ExpectedException(typeof(PanelException))]
    public void ModifyPanel_NullTeamThrowsException()
    {
        // Arrange
        var originalUser = new User ("Juan", "Perez" , "juanPerez@gmail.com", new DateTime(1990, 1, 1), "Gg8-ttttt", "User");
        User admin = new User ("Toams", "Dartayete", "tomsondartayete@gmail.com", new DateTime(2003, 1, 1), "Td8-ttttt", "Administrator");
        Team team = TeamsRepositoryMemory.teamPreLoad[0];
        originalTeam.AddUser(originalUser,admin);

        var panel = new Panel("Initial Panel", "Initial Description", originalUser, originalTeam);

        // Act
        panel.ModifyPanels("New Panel Name", "New Description", originalUser, null);
    }
    [TestMethod]
    [ExpectedException(typeof(PanelException))]
    public void ModifyPanel_InvalidCreatorUserThrowsException()
    {
        // Arrange
        var originalUser = new User ("Juan", "Perez" , "juanPerez@gmail.com", new DateTime(1990, 1, 1), "Gg8-ttttt", "User");
        User admin = new User ("Toams", "Dartayete", "tomsondartayete@gmail.com", new DateTime(2003, 1, 1), "Td8-ttttt", "Administrator");
        Team team = TeamsRepositoryMemory.teamPreLoad[0];
        originalTeam.AddUser(originalUser,admin);

        var invalidUser = new User ("Tomas", "Dartayete" , "tomasDartayete@gmail.com", new DateTime(1990, 1, 1), "Gg8-ttttt", "User");
        var panel = new Panel("Initial Panel", "Initial Description", originalUser, originalTeam);

        // Act
        panel.ModifyPanels("New Panel Name", "New Description", invalidUser, originalTeam);

        // Assert handled by ExpectedException
    }
    
    [TestMethod]
    //[ExpectedException(typeof(PanelException))]
    public void ModifyPanel_NullNameOrDescriptionKeepsOriginalValues()
    {
        // Arrange
        var originalUser = new User ("Juan", "Perez" , "juanPerez@gmail.com", new DateTime(1990, 1, 1), "Gg8-ttttt", "User");
        User admin = new User ("Toams", "Dartayete", "tomsondartayete@gmail.com", new DateTime(2003, 1, 1), "Td8-ttttt", "Administrator");
        Team team = TeamsRepositoryMemory.teamPreLoad[0];
        originalTeam.Add(originalUser,admin);

        var panel = new Panel("Initial Panel", "Initial Description", originalUser, originalTeam);

        // Act
        panel.ModifyPanels(null, "New Description", originalUser, originalTeam);

        // Assert
        Assert.AreEqual("Initial Panel", panel.PanelName);  // Name should not change
        Assert.AreEqual("New Description", panel.PanelDescription);  // Description should change

        // Act
        panel.ModifyPanels("New Name", null, originalUser, originalTeam);

        // Assert
        Assert.AreEqual("New Name", panel.PanelName);  // Name should change
        Assert.AreEqual("New Description", panel.PanelDescription);  // Description should not change
    }*/
}
