using Domain;

namespace Repository;

public class TeamsRepositoryMemory : IRepository<Team, string>
{
    private readonly List<Team> _teams;
    public static List<Team> teamPreLoad = new List<Team>()
    {
        
        new Team("NameTest",UserRepositoryMemory.userPreLoad[0] , new DateTime(1990, 1, 1) , "TestTestTest",10, UserRepositoryMemory.userPreLoad, new List<Panel>())
        
    };
    
    public TeamsRepositoryMemory()
    {
        _teams = new List<Team>(teamPreLoad);
    }
    
    public Team Add(Team team)
    {
        
        if (team == null)
            throw new ArgumentNullException(nameof(team));

        _teams.Add(team);
        return team;
    }

    public void Remove(Team team)
    {
        if (team == null)
            throw new ArgumentNullException(nameof(team));

        _teams.Remove(team);    }

    public Team FindByParameter(string teamName)
    {
        if (string.IsNullOrWhiteSpace(teamName))
        {
            throw new ArgumentException("El nombre del equipo no puede estar vacío o nulo.", nameof(teamName));
        }

        return _teams.FirstOrDefault(u => u.TeamName.ToLower().Equals(teamName.ToLower(), StringComparison.OrdinalIgnoreCase));
    }

    public bool Exists(string teamName)
    {
        return _teams.Any(t => t.TeamName.ToLower().Equals(teamName.ToLower(), StringComparison.OrdinalIgnoreCase));
    }

    public IList<Team> GetList()
    {
        return _teams;
    }

    public void Update(Team team)
    {
        var existingItem = FindByParameter(team.TeamName);
        if (existingItem != null)
        {
            _teams.Remove(existingItem);
            _teams.Add(team);
        }    }
}