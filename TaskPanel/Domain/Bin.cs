using System.ComponentModel.DataAnnotations.Schema;
using Domain;

public class Bin
{
    public Bin()
    {
        CantMax = 10;
    }

    public Bin(int cantMax)
    {
        Tasks = new List<PanelTask>();
        CantMax = 10;
        CantAct = 0;
    }

    public virtual List<PanelTask> Tasks { get; set; }

    public int Id { get; set; }

    public virtual User? userBin { get; set; }

    [ForeignKey("User")] public int? UserId { get; set; }

    /*
    public List<PanelTask> Tasks
    {
        get { return _tasks; }
        set { _tasks = value;}
    }
    */

    public int CantMax { get; set; }

    public int CantAct { get; set; }

    public void RemoveTask(PanelTask task)
    {
        if (task == null) throw new ArgumentNullException(nameof(task), "La tarea no puede ser nula.");

        if (!Tasks.Contains(task))
            throw new InvalidOperationException("La tarea no se encuentra en la lista de tareas.");

        Tasks.Remove(task);
    }

    public void AddTask(PanelTask task)
    {
        if (task == null) throw new ArgumentNullException(nameof(task), "La tarea no puede ser nula.");

        task.BinId = Id; // Asigna el BinId a la tarea
        Tasks.Add(task);
    }
}