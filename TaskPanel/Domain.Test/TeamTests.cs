using Domain.ExceptionsDomain;

namespace Domain.Test;

[TestClass]

public class TeamTests
{
    [TestMethod]
    public void createTeam()
    {
        Team newTeam = new Team();
        
        Assert.IsNotNull(newTeam);
    }
    [TestMethod]
    public void CreateTeamWithAllParametersValid()
    {
       User createUser = new User("Name", "Lastname", "emailadmin@gmail.com", new DateTime(1990, 1, 1), "Gg8-ttttt",
           "Administrator");
       string nameExpected = "TeamObli";
       DateTime creationDateExpected = new DateTime(1980, 12, 31);
       string descriptionExpected = "Proyect Team";
       int maxUsersExpected = 10;
       List<User> users = new List<User>
       {
           new User { Name = "UserOne" },
           new User { Name = "UserTwo" },
           new User { Name = "UserThree" }
       };
        
       Team team = new Team(nameExpected,createUser, creationDateExpected, descriptionExpected, maxUsersExpected,users);
    
       Assert.AreEqual(nameExpected, team.TeamName);
       Assert.AreEqual(creationDateExpected, team.CreationDate);
       Assert.AreEqual(descriptionExpected, team.TeamDescription);
       Assert.AreEqual(maxUsersExpected, team.MaxUsers);
       Assert.AreEqual(users.Count, team.ListUser.Count); 
       CollectionAssert.AreEqual(users, team.ListUser); 
       
    }
    [TestMethod]
    public void CreateTeam_ShouldThrowException_WhenUserIsNotAdmin()
    {
        // Arrange
        User createUserNoAdmin = new User("Name", "Lastname", "emailadmin@gmail.com", new DateTime(1990, 1, 1), "Gg8-ttttt",
            "User");

        List<User> users = new List<User>
        {
            new User { Name = "UserOne" },
            new User { Name = "UserTwo" },
            new User { Name = "UserThree" }
        };

        Assert.ThrowsException<TeamException>(() => { 
            var team = new Team("TeamName", createUserNoAdmin, DateTime.Now, "Test",10,users );
        }, "Only administrators can create teams.");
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
    
    /*[TestMethod]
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
    }*/

    [TestMethod]    
    public void Team_WhenUserListIsEmpty_ShouldThrowTeamException()
    {
        // Arrange
        User createUser = new User("Name", "Lastname", "emailadmin@gmail.com", new DateTime(1990, 1, 1), "Gg8-ttttt",
            "Administrator");
        string teamName = "Team A";
        DateTime creationDate = DateTime.Now;
        string teamDescription = "Description of the team";
        int maxUsers = 5;
        List<User> emptyUsersList = new List<User>();  

        Assert.ThrowsException<TeamException>(() => new Team(teamName,createUser, creationDate, teamDescription, maxUsers, emptyUsersList));
    }
    
    [TestMethod]
    public void TeamWhenUserListExceedsMaxUserShouldThrowTeamException()
    {
        User createUser = new User("Name", "Lastname", "emailadmin@gmail.com", new DateTime(1990, 1, 1), "Gg8-ttttt",
            "Administrator");
        string teamName = "Team A";
        DateTime creationDate = DateTime.Now;
        string teamDescription = "Description of the team";
        int maxUsers = 3;  
        List<User> users = new List<User>
        {
            new User { Name = "UserOne" },
            new User { Name = "UserTwo" },
            new User { Name = "UserThree" },
            new User { Name = "UserFour" }  
        };
        
        Assert.ThrowsException<TeamException>(() => new Team(teamName,createUser, creationDate, teamDescription, maxUsers, users));
    }

}

