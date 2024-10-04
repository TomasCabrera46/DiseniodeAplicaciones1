using Domain;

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
        throw new NotImplementedException();
    }

    public void Remove(PanelTask item)
    {
        throw new NotImplementedException();
    }

    public PanelTask FindByParameter(string t)
    {
        throw new NotImplementedException();
    }

    public IList<PanelTask> GetList()
    {
        throw new NotImplementedException();
    }

    public bool Exists(string key)
    {
        throw new NotImplementedException();
    }

    public void Update(PanelTask item)
    {
        throw new NotImplementedException();
    }
}