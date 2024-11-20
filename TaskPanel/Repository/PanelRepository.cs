using Domain;
using Microsoft.EntityFrameworkCore;


namespace Repository;

public class PanelRepositoryMemory : IRepository<Panel,string>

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
            throw new ArgumentException("El nombre del panel no puede estar vacío o nulo.", nameof(panelName));
        }

        // Ajuste de entrada
        panelName = panelName.ToLower();

        // Log detallado para ver si el nombre que buscamos coincide con los almacenados
        Console.WriteLine($"Buscando Panel con nombre: '{panelName}'");

        // Incluir Team y Tasks para cargar datos relacionados
        var panel = _context.Panels
            .Include(p => p.Team)
            .Include(p => p.Tasks)
            .FirstOrDefault(p => p.PanelName.ToLower() == panelName);

        if (panel == null)
        {
            var allPanelNames = _context.Panels.Select(p => p.PanelName.ToLower()).ToList();
            Console.WriteLine("Nombres de paneles en la base de datos:");
            foreach (var name in allPanelNames)
            {
                Console.WriteLine(name);
            }
        }
        
        
        if (panel == null)
        {
            Console.WriteLine($"No se encontró el panel con nombre: '{panelName}' en la base de datos.");
        }
        else
        {
            Console.WriteLine($"Panel encontrado: '{panel.PanelName}' para el equipo '{panel.Team.TeamName}'");
        }

        return panel;
    }
    
    public Panel FindByParameter(int panelId)
    {
        if (panelId <= 0)
        {
            throw new ArgumentException("El id del panel no puede ser menor o igual a cero.", nameof(panelId));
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
        .ToList();    }

    public bool Exists(string key)
    {
        return _context.Panels.Any(t => t.PanelName.Equals(key, StringComparison.OrdinalIgnoreCase));
    }

    public void Update(Panel updatedPanel)
    {
        var existingPanel = _context.Panels
            .Include(p => p.Team)  // Incluir Team si es necesario
            .FirstOrDefault(p => p.Id == updatedPanel.Id);  // Buscar por clave primaria

        if (existingPanel != null)
        {
            // Actualizamos los valores del Panel existente
            existingPanel.PanelName = updatedPanel.PanelName;
            existingPanel.PanelDescription = updatedPanel.PanelDescription;
            existingPanel.TeamId = updatedPanel.TeamId;

            // Opcional: forzar estado a 'Modified' si fuera necesario
            _context.Entry(existingPanel).State = EntityState.Modified;

            // Guardamos cambios
            _context.SaveChanges();
        }
        else
        {
            throw new InvalidOperationException("El panel a actualizar no se encontró en la base de datos.");
        }
    }


}