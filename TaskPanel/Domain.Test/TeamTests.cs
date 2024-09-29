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
       int maxUsersExpected = 10;
        
       Team team = new Team(nameExpected, creationDateExpected, descriptionExpected, maxUsersExpected);
    
       Assert.AreEqual(nameExpected, team.TeamName);
       Assert.AreEqual(creationDateExpected, team.CreationDate);
       Assert.AreEqual(descriptionExpected, team.TeamDescription);
       Assert.AreEqual(maxUsersExpected, team.MaxUsers);
       
    }
    [TestMethod]
    [ExpectedException(typeof(TeamException))]
    public void TeamNameEmptyException()
    {
        
        string nameExpected = "";
        Team team = new Team();
        team.TeamName = nameExpected;
        Assert.ThrowsException<TeamException>((() => team.TeamName = nameExpected));
    }
    
    [TestMethod]
    [ExpectedException(typeof(TeamException))]
    public void TeamNameNullException()
    {
        string nameExpected = null;
        Team team = new Team();
        team.TeamName = nameExpected;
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
        Team team = new Team();
        team.TeamDescription = descriptionExpected;
        Assert.ThrowsException<TeamException>((Action)(() => team.TeamDescription = descriptionExpected));
    }
    
    [TestMethod]
    [ExpectedException(typeof(TeamException))]
    public void TeamDescriptionNullException()
    {
        string descriptionExpected = null;
        Team team = new Team();
        team.TeamDescription = descriptionExpected;
        Assert.ThrowsException<TeamException>((() => team.TeamDescription = descriptionExpected));
    }
    
    [TestMethod]
    [ExpectedException(typeof(TeamException))]
    public void TeamMaxUsers0Exception()
    {
        int maxUsers = 0;
        Team team = new Team();
        team.MaxUsers = maxUsers;
        Assert.ThrowsException<TeamException>((() => team.MaxUsers = maxUsers));
    }
    
    [TestMethod]
    public void AddUserShouldThrowExceptionWhenMaxUsersExceeded()
    {
        User u1 = new User();
        User u2 = new User();
        User u3 = new User();
        User u4 = new User();
        User admin = new User();
        u1.Name = "one";
        u2.Name = "two";
        u3.Name = "three";
        u4.Name = "four";
        admin.Rol = "administrator";
        
        Team team = new Team();
        int maxCantUsers = 3;
        team.MaxUsers = maxCantUsers;

        team.AddUser(u1, admin);
        team.AddUser(u2, admin);
        team.AddUser(u3, admin);

        team.AddUser(u4, admin);
        Assert.ThrowsException<InvalidOperationException>(() => team.AddUser(u4, admin));
    }

    [TestMethod]
    public void JoinUserUserIsAddedCorrectlyValidAdmin()    {
        Team team = new Team();
        User newUser = new User("Pedro", "user");
        User admin = new User("Admin", "admin") { Rol = "administrator" }; 
    

        bool result = team.AddUser(newUser, admin);

        
        Assert.IsTrue(result); 
        Assert.AreEqual(1, team.ListUser.Count); 
    }
    
    [TestMethod]
    public void JoinUserCannotAddIfNotAdministrator()
    {
        Team team = new Team();
        User newUser = new User("Pedro", "user");
        User noAdmin = new User("Pepe" , "user") { Rol = "user" }; 

        var ex = Assert.ThrowsException<UserException>(() => team.AddUser(newUser, noAdmin));

        Assert.AreEqual("Only administrators can perform this operation.", ex.Message);
    }

}