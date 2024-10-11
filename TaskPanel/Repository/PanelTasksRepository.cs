using Domain;
using Dtos;

namespace Repository;

public class PanelTasksRepositoryMemory : IRepository<PanelTask,string>
{
    private readonly List<PanelTask> _tasks;

    
    public PanelTasksRepositoryMemory()
    {
        _tasks = new List<PanelTask>();
    }


    public PanelTask Add(PanelTask item)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item));

        _tasks.Add(item);
        return item;
    }

    public void Remove(PanelTask item)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item));

        _tasks.Remove(item);     }

    public PanelTask FindByParameter(string t)
    {
        if (string.IsNullOrWhiteSpace(t))
        {
            throw new ArgumentException("The panel name cannot be empty or null.", nameof(t));
        }

        return _tasks.FirstOrDefault(u => u.TaskTitle.ToLower().Equals(t.ToLower(), StringComparison.OrdinalIgnoreCase));    }

    public IList<PanelTask> GetList()
    {
        return _tasks;
    }

    public bool Exists(string key)
    {
        throw new NotImplementedException();
    }

    public void Update(PanelTask item)
    {
        var existingItem = FindByParameter(item.TaskTitle);
        if (existingItem != null)
        {
            _tasks.Remove(existingItem);
            _tasks.Add(item);
        }    
    }
    
    
}