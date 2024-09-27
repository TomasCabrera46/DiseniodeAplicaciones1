using Domain.ExceptionsDomain;

namespace Domain.Test;

[TestClass]

public class TeamTests
{
    [TestMethod]
    public void CreateTeam()
    {
       string nameExpected = "TeamObli";
        
       Team team = new Team(nameExpected);
    
       Assert.AreEqual(nameExpected, team.TeamName);
    }
    [TestMethod]
    [ExpectedException(typeof(UserException))]
    public void TeamNameEmptyException()
    {
        
        string nameExpected = "";
        Team team = new Team(nameExpected);
        var emptyName = "";
        Assert.ThrowsException<UserException>((Action)(() => team.TeamName = emptyName));
    }
    
    
}