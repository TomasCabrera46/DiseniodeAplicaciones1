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

    // Test para Add
    [TestMethod]
    public void Add_Team_Should_Add_Team_To_Repository()
    {
        // Arrange
        var team = new Team { TeamName = "Team A" };

        // Act
        var result = _teamsRepository.Add(team);

        // Assert
        Assert.IsTrue(_teamsRepository.GetList().Contains(team));
        Assert.AreEqual(team, result);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void Add_Team_Should_Throw_ArgumentNullException_When_Team_Is_Null()
    {
        // Act
        _teamsRepository.Add(null);
    }

    // Test para Remove
    [TestMethod]
    public void Remove_Team_Should_Remove_Team_From_Repository()
    {
        // Arrange
        var team = new Team { TeamName = "Team A" };
        _teamsRepository.Add(team);

        // Act
        _teamsRepository.Remove(team);

        // Assert
        Assert.IsFalse(_teamsRepository.GetList().Contains(team));
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void Remove_Team_Should_Throw_ArgumentNullException_When_Team_Is_Null()
    {
        // Act
        _teamsRepository.Remove(null);
    }

    // Test para FindByParameter
    [TestMethod]
    public void FindByParameter_Should_Return_Correct_Team_By_Name()
    {
        // Arrange
        var team = new Team { TeamName = "Team A" };
        _teamsRepository.Add(team);

        // Act
        var result = _teamsRepository.FindByParameter("Team A");

        // Assert
        Assert.AreEqual(team, result);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void FindByParameter_Should_Throw_ArgumentException_When_TeamName_Is_Empty()
    {
        // Act
        _teamsRepository.FindByParameter("");
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void FindByParameter_Should_Throw_ArgumentException_When_TeamName_Is_Null()
    {
        // Act
        _teamsRepository.FindByParameter(null);
    }

    // Test para Exists
    [TestMethod]
    public void Exists_Should_Return_True_If_Team_Exists()
    {
        // Arrange
        var team = new Team { TeamName = "Team A" };
        _teamsRepository.Add(team);

        // Act
        var result = _teamsRepository.Exists("Team A");

        // Assert
        Assert.IsTrue(result);
    }

    [TestMethod]
    public void Exists_Should_Return_False_If_Team_Does_Not_Exist()
    {
        // Act
        var result = _teamsRepository.Exists("Nonexistent Team");

        // Assert
        Assert.IsFalse(result);
    }

    // Test para GetList
    [TestMethod]
    public void GetList_Should_Return_All_Teams()
    {
        // Arrange
        var team1 = new Team { TeamName = "Team A" };
        var team2 = new Team { TeamName = "Team B" };
        _teamsRepository.Add(team1);
        _teamsRepository.Add(team2);

        // Act
        var result = _teamsRepository.GetList();

        // Assert
        Assert.IsTrue(result.Contains(team1));
        Assert.IsTrue(result.Contains(team2));
    }

    // Test para Update
    [TestMethod]
    public void Update_Team_Should_Update_Existing_Team()
    {
        // Arrange
        var team = new Team { TeamName = "Team A" };
        _teamsRepository.Add(team);

        var updatedTeam = new Team { TeamName = "Team A", TeamDescription = "Updated Team A" };

        // Act
        _teamsRepository.Update(updatedTeam);

        // Assert
        var result = _teamsRepository.FindByParameter("Team A");
        Assert.AreEqual("Updated Team A", result.TeamDescription);
    }
}
