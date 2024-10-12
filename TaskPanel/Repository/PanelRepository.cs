using Domain;

namespace Repository;

public class PanelRepositoryMemory : IRepository<Panel,string>

{
    private readonly List<Panel> _panels;

    public static List<Panel> panelPreLoad = new List<Panel>()
    {
        
    new Panel("Test","TestTest",UserRepositoryMemory.userPreLoad[1],TeamsRepositoryMemory.teamPreLoad[0],new List<PanelTask>())        
    };
    
    public PanelRepositoryMemory()
    {
        _panels = new List<Panel>(panelPreLoad);
    }
    
  
    
    public Panel Add(Panel item)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item));

        _panels.Add(item);
        return item;
    }

    public void Remove(Panel item)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item));

        _panels.Remove(item);    
    }

   
    
    public Panel FindByParameter(string t)
    {
        if (string.IsNullOrWhiteSpace(t))
        {
            throw new ArgumentException("The panel name cannot be empty or null.", nameof(t));
        }

        return _panels.FirstOrDefault(u => u.PanelName.ToLower().Equals(t.ToLower(), StringComparison.OrdinalIgnoreCase));
    }
    
    public Panel FindByTwoParameters(string teamOriginal, string nameOriginal)
    {
        return _panels.FirstOrDefault(p => 
            p.PanelTeam.TeamName.ToLower() == teamOriginal.ToLower() && 
            p.PanelName.ToLower() == nameOriginal.ToLower());
    }

    public IList<Panel> GetList()
    {
        return _panels;
    }

    public bool Exists(string key)
    {
        return _panels.Any(t => t.PanelName.Equals(key, StringComparison.OrdinalIgnoreCase));
    }

    public void Update(Panel item)
    {
        var existingItem = FindByParameter(item.PanelName);
        if (existingItem != null)
        {
            _panels.Remove(existingItem);
            _panels.Add(item);
        }
    } 
    
   
}
