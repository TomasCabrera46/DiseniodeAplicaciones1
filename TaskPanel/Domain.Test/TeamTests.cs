using Domain.ExceptionsDomain;

namespace Domain.Test;

[TestClass]

public class TeamTests
{
    [TestMethod]
    public void CreateTeam()
    {
       string nameExpected = "TeamObli";
       DateTime creationDateExpected = new DateTime(1980, 12, 31);
       string descriptionExpected = "Proyect Team";
       string maxUsersExpected = "10";
        
       Team team = new Team(nameExpected, creationDateExpected);
    
       Assert.AreEqual(nameExpected, team.TeamName);
       Assert.AreEqual(creationDateExpected, team.CreationDate);
    }
    [TestMethod]
    [ExpectedException(typeof(TeamException))]
    public void TeamNameEmptyException()
    {
        
        string nameExpected = "";
        Team team = new Team(nameExpected);
        Assert.ThrowsException<TeamException>((Action)(() => team.TeamName = nameExpected));
    }
    
    [TestMethod]
    [ExpectedException(typeof(TeamException))]
    public void TeamNameNullException()
    {
        string nameExpected = null;
        Team team = new Team(nameExpected);
        Assert.ThrowsException<TeamException>((() => team.TeamName = nameExpected));

    }
    
    [TestMethod]
    [ExpectedException(typeof(TeamException))]
    public void DateOfCreationGreaterThanCurrent()
    {
        Team newTeam = new Team();
        DateTime dateFuture = DateTime.Now.AddYears(1);
        newTeam.CreationDate = dateFuture;
        Assert.ThrowsException<TeamException>((() => newTeam.CreationDate = dateFuture));

    }
    
    [TestMethod]
    [ExpectedException(typeof(TeamException))]
    public void CreationDateMustNotBeTooOld()
    {
        Team newTeam = new Team();
        DateTime dateTooOld = new DateTime(1800, 1, 1);
        newTeam.CreationDate = dateTooOld;
        Assert.ThrowsException<TeamException>((() => newTeam.CreationDate = dateTooOld));

    }
    
    [TestMethod]
    [ExpectedException(typeof(TeamException))]
    public void TeamDescriptionEmptyException()
    {
        
        string descriptionExpected = "";
        Team team = new Team(descriptionExpected);
        Assert.ThrowsException<TeamException>((Action)(() => team.TeamName = descriptionExpected));
    }
    
    [TestMethod]
    [ExpectedException(typeof(TeamException))]
    public void TeamDescriptionNullException()
    {
        string descriptionExpected = null;
        Team team = new Team(descriptionExpected);
        Assert.ThrowsException<TeamException>((() => team.TeamName = descriptionExpected));
    }
    
    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void AddUser_ShouldThrowException_WhenMaxUsersExceeded()
    {
        // Arrange
        User u1 = new User();
        User u2 = new User();
        User u3 = new User();
        User u4 = new User();
        u1.Name = "one";
        u2.Name = "two";
        u3.Name = "three";
        u4.Name = "four";
        Team team = new Team();
        int maxCantUsers = 3;
        team.MaxUsers = maxCantUsers;

        // Act
        team.AddUser(u1);
        team.AddUser(u2);
        team.AddUser(u2);

        // This should throw an exception
        team.AddUser(u4);
        Assert.ThrowsException<InvalidOperationException>(() => team.AddUser(u4));
    }
    /*[TestMethod]
    [ExpectedException(typeof(TeamException))]
    public void CreateTeam_ShouldCreateTeamSuccessfully_WhenValidAdminAndUsersAreProvided()
    {
        // Arrange
        var adminUser = new User("Tomas", "Perez","tomasperez@gmail.com", new DateTime(2003/12/02),"A1b2c3#tt","administrator");
        var normalUser = new User("Gonzalo", "Cabrera","gonzalocabrara@gmail.com", new DateTime(2004/02/04),"A1b2c3#tt","user");
        var initialUsers = new List<User> { normalUser };
        var team = new Team();

        // Act
        team.CreateTeam(adminUser, "Development Team", DateTime.Now, "Team for software development", 5, initialUsers);

        // Assert
        Assert.AreEqual("Development Team", team.TeamName);
        Assert.AreEqual(2, Team.ListUser.Count); // El equipo debe incluir al admin y al normalUser
    }*/
    
}