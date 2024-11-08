using System.ComponentModel.DataAnnotations.Schema;
using Domain;

public class Bin
{
    private int _cantMax;
    private int _cantAct;

    public virtual List<PanelTask> Tasks { get; set; }

    public int Id { get; set; }
    
    public virtual User? userBin { get; set; }
    
    [ForeignKey("User")]
    public int? UserId { get; set; }

    /*
    public List<PanelTask> Tasks
    {
        get { return _tasks; }
        set { _tasks = value;}
    }
    */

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
        //_tasks = new List<PanelTask>();
        _cantMax = 10;
        _cantAct = 0;
    }

    public void RemoveTask(PanelTask task)
    {
        Tasks.Remove(task);
    }


    public void AddTask(PanelTask task)
    {
        task.BinId = this.Id; // Asigna el BinId a la tarea
        Tasks.Add(task);
    }
}
