using Domain.ExceptionsDomain;

namespace Domain.Tests;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Domain;
using Domain.ExceptionsDomain;

[TestClass]

public class PanelTests 
{
    [TestMethod]

    public void CreatePanel()
    {
        string namePanelExpected = "PanelGTI";
        string descriptionPanelExpected = "PanelDescription";
        User creatorUser = new User();
        Team panelTeam = new Team();
        Panel panel = new Panel(namePanelExpected);
        Assert.AreEqual(namePanelExpected, panel.PanelName);
    }
    
    [TestMethod]
    [ExpectedException(typeof(PanelException))]
    public void PanelNameEmptyException()
    {
        string nameExpected = "";
        Panel panel = new Panel(nameExpected);
        Assert.ThrowsException<PanelException>((Action)(() => panel.PanelName = nameExpected));
    }
    
    [TestMethod]
    [ExpectedException(typeof(PanelException))]
    public void PanelNameNullException()
    {
        string nameExpected = null;
        Panel panel = new Panel(nameExpected);
        Assert.ThrowsException<PanelException>((() => panel.PanelName = nameExpected));

    }
    
    [TestMethod]
    [ExpectedException(typeof(PanelException))]
    public void PanelDescriptionEmptyException()
    {
        string descriptionExpected = "";
        Panel panel = new Panel(descriptionExpected);
        Assert.ThrowsException<PanelException>((Action)(() => panel.PanelDescription = descriptionExpected));
    }
    
    [TestMethod]
    [ExpectedException(typeof(PanelException))]
    public void PanelDescriptionNullException()
    {
        string descriptionExpected = null;
        Panel panel = new Panel(descriptionExpected);
        Assert.ThrowsException<PanelException>((() => panel.PanelDescription = descriptionExpected));
    }
    
    [TestMethod]
    [ExpectedException(typeof(PanelException))]
    public void PanelCreatorUserNullException()
    {
        Panel panel = new Panel("Test Panel", "Test Description", null, new Team());
        Assert.ThrowsException<PanelException>(() => panel.CreatorUser = null);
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
    [ExpectedException(typeof(PanelException))]
    public void PanelWithValidTeamAndCreatorUser()
    {
        // Crear usuario y equipo, y agregar el usuario al equipo
        User creatorUser = new User ("Name", "Lastname", "email@example.com", new DateTime(1990, 1, 1), "Gg8-ttttt", "User");
        Team team = new Team();
        team.AddUser(creatorUser);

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
        Team team = new Team();
        team.AddUser(creatorUser);

        // Crear otro usuario que no esté en el equipo
        User invalidUser = new User ("Carlos", "Torres", "Torresemail@example.com", new DateTime(1999, 1, 1), "Torres8-5t", "User");

        // El panel se crea correctamente con un usuario válido
        Panel panel = new Panel("Valid Panel", "Valid Description", creatorUser, team);

        // Intentar cambiar a un usuario que no pertenece al equipo debe lanzar excepción
        panel.CreatorUser = invalidUser;
    }
    
    [TestMethod]
    public void ModifyPanel_SuccessfullyModifiesProperties()
    {
        // Arrange
        var originalUser = new User ("Juan", "Perez" , "juanPerez@gmail.com", new DateTime(1990, 1, 1), "Gg8-ttttt", "User");
        var newUser = new User  ("Tomas", "Dartayete" , "tomasDartayete@gmail.com", new DateTime(1990, 1, 1), "Gg8-ttttt", "User");
        var originalTeam = new Team();
        originalTeam.AddUser(originalUser);
        var newTeam = new Team();
        newTeam.AddUser(newUser);

        var panel = new Panel("Initial Panel", "Initial Description", originalUser, originalTeam);

        // Act
        panel.ModifyPanels("Updated Panel", "Updated Description", newUser, newTeam);

        // Assert
        Assert.AreEqual("Updated Panel", panel.PanelName);
        Assert.AreEqual("Updated Description", panel.PanelDescription);
        Assert.AreEqual(newUser, panel.CreatorUser);
        Assert.AreEqual(newTeam, panel.PanelTeam);
    }
}