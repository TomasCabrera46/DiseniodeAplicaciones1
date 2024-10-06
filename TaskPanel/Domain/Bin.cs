using Domain;

public class Bin
{
    private List<Panel> _panels;
    private List<PanelTask> _tasks;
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

    public void AddPanel(Panel panel)
    {
        if (_cantAct < _cantMax)
        {
            _panels.Add(panel);
            _cantAct++;
            Console.WriteLine("Panel added to the recycle bin.");
        }
        else
        {
            Console.WriteLine("Maximum capacity reached. The panel will be permanently deleted.");
        }
    }

    public void AddTask(PanelTask task)
    {
        if (_cantAct < _cantMax)
        {
            _tasks.Add(task);
            _cantAct++;
            Console.WriteLine("Task added to the recycle bin.");
        }
        else
        {
            Console.WriteLine("Maximum capacity reached. The task will be permanently deleted.");
        }
    }

    public void RestorePanel(Panel panel)
    {
        if (_panels.Remove(panel))
        {
            _cantAct--;
            Console.WriteLine("Panel restored from the recycle bin.");
        }
        else
        {
            Console.WriteLine("The panel is not in the recycle bin.");
        }
    }

    public void RestoreTask(PanelTask task)
    {
        if (_tasks.Remove(task))
        {
            _cantAct--;
            Console.WriteLine("Task restored from the recycle bin.");
        }
        else
        {
            Console.WriteLine("The task is not in the recycle bin.");
        }
    }
}
