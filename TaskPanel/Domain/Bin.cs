using System.ComponentModel.DataAnnotations.Schema;
using Domain;

public class Bin
{
    public Bin()
    {
        CantMax = 10;
        CantAct = 0;
        Tasks = new List<PanelTask>();
    }

    public Bin(int cantMax)
    {
        CantMax = cantMax;
        CantAct = 0;
        Tasks = new List<PanelTask>();
    }

    public virtual List<PanelTask> Tasks { get; set; }

    public int Id { get; set; }

    public virtual User? userBin { get; set; }

    [ForeignKey("User")] public int? UserId { get; set; }

    public int CantMax { get; set; }

    public int CantAct { get; set; }

    public void RemoveTask(PanelTask task)
    {
        if (task == null) throw new ArgumentNullException(nameof(task), "The task cannot be null.");

        if (!Tasks.Contains(task))
            throw new InvalidOperationException("The task is not found in the task list.");

        Tasks.Remove(task);
    }

    public void AddTask(PanelTask task)
    {
        if (task == null) throw new ArgumentNullException(nameof(task), "The task cannot be null.");

        task.BinId = Id;
        Tasks.Add(task);
    }
}