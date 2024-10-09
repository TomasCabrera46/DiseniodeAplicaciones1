using Domain;

public class Bin
{
    private List<Panel> _panels = new List<Panel>();
    private List<PanelTask> _tasks = new List<PanelTask>();
    private int _cantMax;
    private int _cantAct;

    public List<Panel> Panels
    {
        get { return _panels; }
    }

    public List<PanelTask> Tasks
    {
        get { return _tasks; }
    }

    public int CantMax
    {
        get { return _cantMax; }
        set { _cantMax = value; }
    }

    public int CantAct
    {
        get { return _cantAct; }
        set => _cantAct = value;
    }


    public Bin()
    {
        CantMax = 10;

    }

    public Bin(int cantMax)
    {
        _panels = new List<Panel>();
        _tasks = new List<PanelTask>();
        _cantMax = 10;
        _cantAct = 0;
    }

    public void RemovePanel(Panel panel)
    {
        Panels.Remove(panel);
    }

    public void RemoveTask(PanelTask task)
    {
        Tasks.Remove(task);
    }

    public void AddPanel(Panel panel)
    {
        Panels.Add(panel);
    }

    public void AddTask(PanelTask task)
    {
        Tasks.Add(task);
    }
}
