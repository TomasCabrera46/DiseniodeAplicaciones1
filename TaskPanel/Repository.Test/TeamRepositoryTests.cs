/*
using Domain;


namespace Repository.Test;

[TestClass]
public class TeamsRepositoryMemoryTests
{
    private TeamsRepositoryMemory _teamsRepository;

    [TestInitialize]
    public void Setup()
    {
        _teamsRepository = new TeamsRepositoryMemory();
    }
    
    [TestMethod]
    public void Add_Team_Should_Add_Team_To_Repository()
    {
        var team = new Team { TeamName = "Team A" };
        var result = _teamsRepository.Add(team);
        Assert.IsTrue(_teamsRepository.GetList().Contains(team));
        Assert.AreEqual(team, result);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void Add_Team_Should_Throw_ArgumentNullException_When_Team_Is_Null()
    {
        _teamsRepository.Add(null);
    }
    
    [TestMethod]
    public void Remove_Team_Should_Remove_Team_From_Repository()
    {
        var team = new Team { TeamName = "Team A" };
        _teamsRepository.Add(team);
        _teamsRepository.Remove(team);
        Assert.IsFalse(_teamsRepository.GetList().Contains(team));
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void Remove_Team_Should_Throw_ArgumentNullException_When_Team_Is_Null()
    {
        _teamsRepository.Remove(null);
    }
    
    [TestMethod]
    public void FindByParameter_Should_Return_Correct_Team_By_Name()
    {
        var team = new Team { TeamName = "Team A" };
        _teamsRepository.Add(team);
        var result = _teamsRepository.FindByParameter("Team A");
        Assert.AreEqual(team, result);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void FindByParameter_Should_Throw_ArgumentException_When_TeamName_Is_Empty()
    {
        _teamsRepository.FindByParameter("");
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void FindByParameter_Should_Throw_ArgumentException_When_TeamName_Is_Null()
    {
        _teamsRepository.FindByParameter(null);
    }
    
    [TestMethod]
    public void Exists_Should_Return_True_If_Team_Exists()
    {
        var team = new Team { TeamName = "Team A" };
        _teamsRepository.Add(team);
        var result = _teamsRepository.Exists("Team A");
        Assert.IsTrue(result);
    }

    [TestMethod]
    public void Exists_Should_Return_False_If_Team_Does_Not_Exist()
    {
        var result = _teamsRepository.Exists("Nonexistent Team");
        Assert.IsFalse(result);
    }
    
    [TestMethod]
    public void GetList_Should_Return_All_Teams()
    {
        var team1 = new Team { TeamName = "Team A" };
        var team2 = new Team { TeamName = "Team B" };
        _teamsRepository.Add(team1);
        _teamsRepository.Add(team2);
        var result = _teamsRepository.GetList();
        Assert.IsTrue(result.Contains(team1));
        Assert.IsTrue(result.Contains(team2));
    }
    
    [TestMethod]
    public void Update_Team_Should_Update_Existing_Team()
    {
        var team = new Team { TeamName = "Team A" };
        _teamsRepository.Add(team);
        var updatedTeam = new Team { TeamName = "Team A", TeamDescription = "Updated Team A" };
        _teamsRepository.Update(updatedTeam);
        var result = _teamsRepository.FindByParameter("Team A");
        Assert.AreEqual("Updated Team A", result.TeamDescription);
    }
}
*/
