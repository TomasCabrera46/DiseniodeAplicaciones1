using Domain;
using Dtos;
using Microsoft.EntityFrameworkCore;


namespace Repository;

public class PanelTasksRepositoryMemory : IRepository<PanelTask,string>
{
    private readonly SqlContext _context;

    
    public PanelTasksRepositoryMemory(SqlContext context)
    {
        _context = context;
    }


    public PanelTask Add(PanelTask item)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item));
        
        item.BinId ??= null; 
        _context.PanelTasks.Add(item);
        _context.SaveChanges();
        return item;
    }

    public void Remove(PanelTask item)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item));

        var taskToRemove = _context.PanelTasks
            .Include(t => t.Panel) 
            .Include(t => t.bin)   
            .FirstOrDefault(t => t.Id == item.Id);

        if (taskToRemove == null)
            throw new InvalidOperationException("La tarea no existe en la base de datos.");

        _context.PanelTasks.Remove(taskToRemove);
        _context.SaveChanges();
        
    }

    public PanelTask FindByParameter(string taskTitle)
    {
        if (string.IsNullOrWhiteSpace(taskTitle))
        {
            throw new ArgumentException("El título de la tarea no puede estar vacío o ser nulo.", nameof(taskTitle));
        }

        taskTitle = taskTitle.Trim().ToLower();  

        Console.WriteLine($"Buscando tarea con título: '{taskTitle}'");

        var allTasks = _context.PanelTasks
            .Include(pt => pt.Panel)
            .ThenInclude(p => p.Team)
            .Include(pt => pt.bin) 
            .Where(pt => pt.Panel != null && pt.Panel.Team != null)  
            .ToList(); 

        Console.WriteLine("Todas las tareas en el contexto antes de la búsqueda:");
        foreach (var t in allTasks)
        {
            Console.WriteLine($"Tarea: '{t.TaskTitle}', Panel: '{t.Panel?.PanelName}', Equipo: '{t.Panel?.Team?.TeamName}'");
        }

        var task = allTasks
            .FirstOrDefault(t => string.Equals(t.TaskTitle.Trim(), taskTitle, StringComparison.OrdinalIgnoreCase));

        if (task == null)
        {
            Console.WriteLine($"No se encontró ninguna tarea con el título: '{taskTitle}'");
        }
        else
        {
            Console.WriteLine($"Tarea encontrada: '{task.TaskTitle}' en el panel: '{task.Panel?.PanelName}' y equipo: '{task.Panel?.Team?.TeamName}'");
        }

        return task;
    }
    
    public PanelTask FindById(int id)
    {
        if (id < 1)
        {
            throw new ArgumentException("Panel Task Id must be at least 1.", nameof(id));
        }

        PanelTask task = _context.PanelTasks
            .Include(pt => pt.Panel)
            .ThenInclude(p => p.Team)
            .Include(pt => pt.bin) 
            .FirstOrDefault(pt => pt.Id == id); 
        return task;
    }

    public IList<PanelTask> GetList()
    {
        return _context.PanelTasks
            .Include(pt => pt.Panel)          
            .ThenInclude(p => p.Team)
            .Include(pt => pt.bin)
            .ToList();
    }


    public bool Exists(string key)
    {
        return _context.PanelTasks.Any(t => t.TaskTitle.Equals(key, StringComparison.OrdinalIgnoreCase));
    }

    public void Update(PanelTask item)
    {
        // Buscar el item existente en la base de datos
        var existingItem = FindByParameter(item.TaskTitle);
    
        if (existingItem != null)
        {
            existingItem.TaskTitle = item.TaskTitle;
            existingItem.TaskDescription = item.TaskDescription;
            existingItem.TaskPriority = item.TaskPriority;
            existingItem.TaskStatus = item.TaskStatus;
            existingItem.TaskExpirationDate = item.TaskExpirationDate;
            existingItem.EstimateTime = item.EstimateTime;
            existingItem.RealTime = item.RealTime;
            existingItem.Panel = item.Panel;
            existingItem.BinId = item.BinId;
            existingItem.IsInBin = item.IsInBin;

            _context.SaveChanges();
        }
        else
        {
            throw new InvalidOperationException("The item to update was not found in the database.");
        }
    }


}