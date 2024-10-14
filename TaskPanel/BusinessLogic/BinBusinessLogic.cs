using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Dtos;
using Repository;

namespace BusinessLogic;

public class BinBusinessLogic
{
    public BinBusinessLogic()
    {
    }
    
    public bool IsBinFull(User user)
    {
        return user.BinUser.CantAct >= user.BinUser.CantMax;
    }
    
     public void AddTaskToBin(PanelTask task, User user)
     {
         task.IsInBin = true;
         if (user.BinUser.CantAct >= 10)
         {
             throw new BinLogicException("Papelera llena"); 
         }
         user.BinUser.AddTask(task);
         user.BinUser.CantAct++;
     }

    public void DeleteTask(PanelTaskDto task, User loggedUser)
    {
        var taskInBin = loggedUser.BinUser.Tasks.FirstOrDefault(t => t.TaskTitle == task.Title &&
                                                               t.Panel.PanelName.ToLower().Equals(task.PanelName.ToLower(), StringComparison.Ordinal)&&
                                                               t.Panel.PanelTeam.TeamName.ToLower().Equals(task.PanelTeam));
        if (taskInBin != null)
        {
            loggedUser.BinUser.RemoveTask(taskInBin);
            loggedUser.BinUser.CantAct--;
            throw new BinLogicException("Task removed from the recycle bin and repository.");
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
        if (loggedUser.BinUser == null)
        {
            throw new BinLogicException("The Bin is null.");
        }
        if (loggedUser.BinUser.Tasks == null)
        {
            throw new BinLogicException("The Bin tasks is null.");
        }
        if (loggedUser.BinUser.Tasks.Count == 0)
        {
            throw new BinLogicException("The Bin is empty.");
        }
        return ConvertListToDto(loggedUser.BinUser.Tasks.ToList());
    }

    public void DeleteAllTasks(User loogedUser)
    {
        if (loogedUser == null)
        {
            throw new BinLogicException("Please login to delete bin.");
        }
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
            Title = task?.TaskTitle ?? string.Empty, // Si es null, asigna un string vacío
            Description = task?.TaskDescription ?? string.Empty,
            Status = task?.TaskStatus ?? string.Empty,
            Priority = task?.TaskPriority ?? default, // Si es null, asigna un valor por defecto
            ExpirationDate = task?.TaskExpirationDate ?? DateTime.MinValue, // Valor mínimo para fechas
            PanelName = task?.Panel?.PanelName ?? string.Empty, // Verifica si task.Panel es null
            PanelTeam = task?.Panel?.PanelTeam?.TeamName ?? string.Empty // Verifica si PanelTeam es null
        };

    }
}