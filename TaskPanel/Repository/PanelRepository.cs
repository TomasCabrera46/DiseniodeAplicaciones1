using Domain;
using Microsoft.EntityFrameworkCore;

namespace Repository;

public class PanelRepositoryMemory : IRepository<Panel, string>

{
    private readonly SqlContext _context;

    public PanelRepositoryMemory(SqlContext context)
    {
        _context = context;
    }

    public Panel Add(Panel item)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item));

        _context.Panels.Add(item);
        _context.SaveChanges();
        return item;
    }

    public void Remove(Panel item)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item));

        _context.Panels.Remove(item);
        _context.SaveChanges();
    }

   
    
    public Panel FindByParameter(string panelName)
    {
        if (string.IsNullOrWhiteSpace(panelName))
        {
            throw new ArgumentException("The panel name cannot be empty or null.", nameof(panelName));
        }

        panelName = panelName.ToLower();

        Console.WriteLine($"Searching Panel with name: '{panelName}'");

        var panel = _context.Panels
            .Include(p => p.Team)
            .Include(p => p.Tasks)
            .FirstOrDefault(p => p.PanelName.ToLower() == panelName);

        if (panel == null)
        {
            var allPanelNames = _context.Panels.Select(p => p.PanelName.ToLower()).ToList();
            Console.WriteLine("Names of panels in the database:");
            foreach (var name in allPanelNames)
            {
                Console.WriteLine(name);
            }
        }
        
        
        if (panel == null)
        {
            Console.WriteLine($"Panel with name: '{panelName}' was not found in the database.");
        }
        else
        {
            Console.WriteLine($"Panel found: '{panel.PanelName}' for team '{panel.Team.TeamName}'");
        }

        return panel;
    }
    
    public Panel FindByParameter(int panelId)
    {
        if (panelId <= 0)
        {
            throw new ArgumentException("The panel id cannot be less than or equal to zero.", nameof(panelId));
        }

        var panel = _context.Panels
            .Include(p => p.Team)
            .Include(p => p.Tasks)
            .FirstOrDefault(p => p.Id == panelId);

        if (panel == null)
        {
            Console.WriteLine($"Could not find panel by id: '{panelId}'.");
        }
        return panel;
    }
    
    public Panel FindById(int id)
    {
        if (id < 1)
        {
            throw new ArgumentException("Panel Id must be at least 1.", nameof(id));
        }
        
        Panel panel = _context.Panels
            .Include(p => p.Team)
            .Include(p => p.Tasks)
            .FirstOrDefault(p => p.Id == id);

        if (panel == null)
        {
            Console.WriteLine($"Could not find panel by id: '{id}'.");
        }
        return panel;
    }

    public Panel FindByTwoParameters(string teamOriginal, string nameOriginal)
    {
        return _context.Panels
            .Include(p => p.Team)
            .Include(p => p.Tasks) 
            .FirstOrDefault(p =>
                p.Team.TeamName.ToLower() == teamOriginal.ToLower() &&
                p.PanelName.ToLower() == nameOriginal.ToLower());
    }

    public IList<Panel> GetList()
    {
        return _context.Panels
            .Include(p => p.Team)
            .Include(p => p.CreatorUser)
            .ToList();
    }

    public bool Exists(string key)
    {
        return _context.Panels.Any(t => t.PanelName.Equals(key, StringComparison.OrdinalIgnoreCase));
    }

    public void Update(Panel updatedPanel)
    {
        var existingPanel = _context.Panels
            .Include(p => p.Team) 
            .FirstOrDefault(p => p.Id == updatedPanel.Id);

        if (existingPanel != null)
        {
            existingPanel.PanelName = updatedPanel.PanelName;
            existingPanel.PanelDescription = updatedPanel.PanelDescription;
            existingPanel.TeamId = updatedPanel.TeamId;

            _context.Entry(existingPanel).State = EntityState.Modified;

            _context.SaveChanges();
        }
        else
        {
            throw new InvalidOperationException("The panel to be updated was not found in the database.");
        }
    }

}