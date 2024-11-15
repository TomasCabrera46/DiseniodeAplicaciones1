using Repository;
using Domain;
using Microsoft.EntityFrameworkCore;


namespace Repository;

public class TeamsRepositoryMemory : IRepository<Team, string>
{
    private readonly SqlContext _context;

    /*public static List<Team> teamsPreLoad = new List<Team>()
    {
        new Team("Team1", UserRepositoryMemory.userPreLoad[0], DateTime.Today, "Team loaded in preload.", 10, UserRepositoryMemory.userPreLoad)
    };*/
    
    public TeamsRepositoryMemory(SqlContext context)
    {
        _context = context;
    }

    public Team Add(Team team)
    {
        if (team == null)
            throw new ArgumentNullException(nameof(team));

        _context.Teams.Add(team);
        _context.SaveChanges();
        return team;
    }

    public void Remove(Team team)
    {
        if (team == null)
            throw new ArgumentNullException(nameof(team));

        _context.Teams.Remove(team);
        _context.SaveChanges();
    }

    public Team FindByParameter(string teamName)
    {
        if (string.IsNullOrWhiteSpace(teamName))
        {
            throw new ArgumentException("El nombre del equipo no puede estar vacío o nulo.", nameof(teamName));
        }

        return _context.Teams.FirstOrDefault(t => t.TeamName.ToLower() == teamName.ToLower());

    }

    public bool Exists(string teamName)
    {
        if (string.IsNullOrWhiteSpace(teamName))
        {
            throw new ArgumentException("The team name cannot be empty or null.", nameof(teamName));
        }

        return _context.Teams.Any(t => t.TeamName.ToLower() == teamName.ToLower());    }

    public IList<Team> GetList()
    {
        return _context.Teams.Include(t => t.Users).ToList();
    }

    public void Update(Team team)
    {
        var existingItem = _context.Teams
            .Include(t => t.Users)    // Incluir la lista de usuarios
            .Include(t => t.Panels)   // Incluir la lista de paneles
            .FirstOrDefault(t => t.Id == team.Id);

        if (existingItem == null)
        {
            throw new ArgumentException($"No se encontró el equipo con el Id '{team.Id}'.");
        }

        // Actualizar solo los campos que han cambiado
        existingItem.TeamName = team.TeamName;
        existingItem.TeamDescription = team.TeamDescription;
        existingItem.MaxUsers = team.MaxUsers;
        existingItem.Users = team.Users;

        try
        {
            // Guardar cambios en el contexto
            _context.Teams.Update(existingItem);
            _context.SaveChanges();
        }
        catch (Exception ex)
        {
            // Manejo de excepciones
            Console.WriteLine($"Error al actualizar el equipo: {ex.Message}");
            throw new InvalidOperationException("Hubo un problema al actualizar el equipo.", ex);
        }
    }



}