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
       List<Panel> emptyPanelsList = new List<Panel>();  
 
       Team team = new Team(nameExpected,createUser, creationDateExpected, descriptionExpected, maxUsersExpected,users, emptyPanelsList);
    
       Assert.AreEqual(nameExpected, team.TeamName);
       Assert.AreEqual(creationDateExpected, team.CreationDate);
       Assert.AreEqual(descriptionExpected, team.TeamDescription);
       Assert.AreEqual(maxUsersExpected, team.MaxUsers);
       Assert.AreEqual(users.Count, team.ListUser.Count); 
       Assert.AreEqual(emptyPanelsList.Count, team.ListPanel.Count);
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
        List<Panel> emptyPanelsList = new List<Panel>();  


        Assert.ThrowsException<TeamException>(() => { 
            var team = new Team("TeamName", createUserNoAdmin, DateTime.Now, "Test",10,users, emptyPanelsList);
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
        List<Panel> emptyPanelsList = new List<Panel>();  

        Assert.ThrowsException<TeamException>(() => new Team(teamName,createUser, creationDate, teamDescription, maxUsers, emptyUsersList,emptyPanelsList));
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
        List<Panel> emptyPanelsList = new List<Panel>();  

        
        
        Assert.ThrowsException<TeamException>(() => new Team(teamName,createUser, creationDate, teamDescription, maxUsers, users,emptyPanelsList));
    }

}

