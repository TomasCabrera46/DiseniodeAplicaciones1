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

        _context.PanelTasks.Add(item);
        _context.SaveChanges();
        return item;
    }

    public void Remove(PanelTask item)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item));

        var taskToRemove = _context.PanelTasks
            .Include(t => t.bin) // Asegura que carga el Bin si lo necesita
            .FirstOrDefault(t => t.Id == item.Id);

        if (taskToRemove == null)
            throw new InvalidOperationException("La tarea no existe en la base de datos.");

        _context.PanelTasks.Remove(taskToRemove);
        _context.SaveChanges();
        
    }

    public PanelTask FindByParameter(string t)
    {
        if (string.IsNullOrWhiteSpace(t))
        {
            throw new ArgumentException("The panel name cannot be empty or null.", nameof(t));
        }

        return _context.PanelTasks
            .FirstOrDefault(u => u.TaskTitle.ToLower() == t.ToLower());
    }
    public IList<PanelTask> GetList()
    {
        return _context.PanelTasks.ToList();
    }

    public bool Exists(string key)
    {
        return _context.PanelTasks.Any(t => t.TaskTitle.Equals(key, StringComparison.OrdinalIgnoreCase));
    }

    public void Update(PanelTask item)
    {
        var existingItem = FindByParameter(item.TaskTitle);
        if (existingItem != null)
        {
            _context.PanelTasks.Update(item);
            _context.SaveChanges();
        }    
    }

}