using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Dtos;
using Repository;

namespace BusinessLogic;

public class BinBusinessLogic
{
    private readonly IRepository<PanelTask, string> _taskrepository;

    public BinBusinessLogic(IRepository<PanelTask,string> taskrepository)
    {
        _taskrepository = taskrepository;
    }

    public bool IsBinFull(User user)
    {
        return user.binUser.CantAct >= user.binUser.CantMax;
    }

    public void AddTaskToBin(PanelTask task, User user)
    {
        task.IsInBin = true;
        if (user.binUser.CantAct >= 10)
        {
            throw new BinLogicException("Papelera llena");
        }
        user.binUser.AddTask(task);
        _taskrepository.Update(task); 
        user.binUser.CantAct++;
    }

    public void DeleteTask(PanelTaskDto task, User loggedUser)
    {
        PanelTask taskInBin = loggedUser.binUser.Tasks.FirstOrDefault(t =>
            t.TaskTitle.ToLower().Equals(task.Title.ToLower(), StringComparison.Ordinal) &&
            t.Panel.PanelName.ToLower().Equals(task.PanelName.ToLower(), StringComparison.Ordinal));
        if (taskInBin != null)
        {
            loggedUser.binUser.RemoveTask(taskInBin);
            loggedUser.binUser.CantAct--;
        }
        else
        {
            throw new BinLogicException("Task not found in the recycle bin.");
        }
    }

    public List<PanelTaskDto> GetUserBinTasks(User loggedUser)
    {
        if (loggedUser == null)
        {
            throw new BinLogicException("Please sign in.");
        }

        if (loggedUser.binUser == null)
        {
            throw new BinLogicException("The Bin is null.");
        }

        if (loggedUser.binUser.Tasks == null)
        {
            throw new BinLogicException("The Bin tasks is null.");
        }

        if (loggedUser.binUser.Tasks.Count == 0)
        {
            throw new BinLogicException("The Bin is empty.");
        }

        return ConvertListToDto(loggedUser.binUser.Tasks.ToList());
    }

    public void DeleteAllTasks(User loogedUser)
    {
        if (loogedUser == null)
        {
            throw new BinLogicException("Please login to delete bin.");
        }

        loogedUser.binUser.Tasks = new List<PanelTask>();
        loogedUser.binUser.CantAct = 0;
    }

    public List<PanelTaskDto> ConvertListToDto(List<PanelTask> list)
    {
        if (list == null)
        {
            throw new BinLogicException("Bin is null.");
        }

        List<PanelTaskDto> dtos = new List<PanelTaskDto>();
        foreach (var panelTask in list)
        {
            PanelTaskDto panelTaskDto = ConvertToDto(panelTask);
            dtos.Add(panelTaskDto);
        }

        return dtos;
    }

    public PanelTaskDto ConvertToDto(PanelTask task)
    {
        if (task == null)
        {
            throw new ArgumentNullException(nameof(task), "TeamDto can not be null.");
        }

        return new PanelTaskDto()
        {
            Title = task?.TaskTitle ?? "Task title", 
            Description = task?.TaskDescription ?? "Task Description",
            Status = task?.TaskStatus ?? string.Empty,
            Priority = task?.TaskPriority ?? "low",
            ExpirationDate = task?.TaskExpirationDate ?? DateTime.MinValue,
            PanelName = task?.Panel?.PanelName ?? "Panel Name",
            PanelTeam = task?.Panel?.Team?.TeamName ?? "Team Name"
        };
    }
}