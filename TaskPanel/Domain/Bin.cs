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
        Tasks = new List<PanelTask>();
        _cantMax = 10;
        _cantAct = 0;
    }

    public void RemoveTask(PanelTask task)
    {
        if (task == null)
        {
            throw new ArgumentNullException(nameof(task), "La tarea no puede ser nula.");
        }

        if (!Tasks.Contains(task))
        {
            throw new InvalidOperationException("La tarea no se encuentra en la lista de tareas.");
        }

        Tasks.Remove(task);
    }

    public void AddTask(PanelTask task)
    {
        if (task == null)
        {
            throw new ArgumentNullException(nameof(task), "La tarea no puede ser nula.");
        }
        
        task.BinId = this.Id; // Asigna el BinId a la tarea
        Tasks.Add(task);
    }
}
