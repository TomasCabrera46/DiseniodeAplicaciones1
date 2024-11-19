using Repository;
using Domain;
using Microsoft.EntityFrameworkCore;


namespace Repository;

public class EpicRepositoryMemory : IRepository<Epic, int>
{
    private readonly SqlContext _context;

    public EpicRepositoryMemory(SqlContext context)
    {
        _context = context;
    }

    public Epic Add(Epic epic)
    {
        if (epic == null)
            throw new ArgumentNullException(nameof(epic));

        _context.Epics.Add(epic);
        _context.SaveChanges();
        return epic;
    }

    public void Remove(Epic epic)
    {
        if (epic == null)
            throw new ArgumentNullException(nameof(epic));

        _context.Epics.Remove(epic);
        _context.SaveChanges();
    }

    public Epic FindByParameter(int id)
    {
        if (id < 1)
        {
            throw new ArgumentException("The id cannot be less than 1.", nameof(id));
        }
        
        return _context.Epics.Include(e => e.PanelTasks)
            .FirstOrDefault(e => e.Id == id);
    }
    
    public Epic FindById(int id)
    {
        if (id < 1)
        {
            throw new ArgumentException("The id cannot be less than 1.", nameof(id));
        }
        
        return _context.Epics.Include(e => e.PanelTasks)
            .FirstOrDefault(e => e.Id == id);
    }

    public bool Exists(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("The epic name cannot be empty or null.", nameof(name));
        }

        return _context.Epics.Any(e => e.Title.ToLower() == name.ToLower());
    }
    
    public bool Exists(int id)
    {
        if (id < 1)
        {
            throw new ArgumentException("Id can not be lower than 1.", nameof(id));
        }

        return _context.Epics.Any(e => e.Id == id);
    }

    public IList<Epic> GetList()
    {
        return _context.Epics.Include(e => e.PanelTasks).ToList();
    }

    public void Update(Epic epic)
    {
        var existingItem = FindByParameter(epic.Id);
        if (existingItem != null)
        {
            _context.Epics.Update(epic);
            _context.SaveChanges();
        }
    }
}