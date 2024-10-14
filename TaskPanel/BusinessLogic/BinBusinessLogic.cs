using Domain;
using Dtos;
using Repository;

namespace BusinessLogic;

public class BinBusinessLogic
{
    private readonly IRepository<Bin,string> _binRepository;
    private readonly IRepository<PanelTask,string> _taskRepository;


    public BinBusinessLogic(IRepository<Bin, string> binRepository, IRepository<PanelTask, string> taskRepository)
    {
        _binRepository = binRepository;
        _taskRepository = taskRepository;
    }
    
    public bool IsBinFull(User user)
    {
        return user.BinUser.CantAct >= user.BinUser.CantMax;
    }
    
     public string AddTaskToBin(PanelTask task, User user)
     {
         task.IsInBin = true;

         if (user.BinUser.CantAct >= 10)
         {
             return "Papelera llena"; 
         }

         user.BinUser.AddTask(task);
         user.BinUser.CantAct++;
         return "Task added to the recycle bin.";
     }

    public string DeleteTask(PanelTask task, User user)
    {
        string ret = string.Empty;

        var taskInBin = user.BinUser.Tasks.FirstOrDefault(t => t.TaskTitle == task.TaskTitle);

        if (taskInBin != null)
        {
            user.BinUser.RemoveTask(taskInBin);
            user.BinUser.CantAct--;

            var taskInRepo = _taskRepository.FindByParameter(task.TaskTitle);  
            if (taskInRepo != null)
            {
                _taskRepository.Remove(taskInRepo);  
            }

            ret = "Task removed from the recycle bin and repository.";
        }
        else
        {
            ret = "Task not found in the recycle bin.";
        }

        return ret;
    }



    public List<PanelTaskDto> GetUserBinTasks(User loggedUser)
    {
        if (loggedUser.BinUser.Tasks.Count == 0)
        {
            throw new Exception("La papelera está vacía.");
        }

        return ConvertListToDto(loggedUser.BinUser.Tasks.ToList());
    }

    public List<PanelTaskDto> ConvertListToDto(List<PanelTask> list)
    {
        return list.Select(task => ConvertToDto(task)).ToList();
    }

    public PanelTaskDto ConvertToDto(PanelTask task)
    {
        if (task == null)
        {
            throw new ArgumentNullException(nameof(task), "Task cannot be null.");
        }

        return new PanelTaskDto()
        {
            Title = task.TaskTitle,
            Description = task.TaskDescription,
            Status = task.TaskStatus,
            Priority = task.TaskPriority,
            ExpirationDate = task.TaskExpirationDate,
            PanelName = task.Panel?.PanelName ?? "No Panel",  // Manejo de nulos
            PanelTeam = task.Panel?.PanelTeam?.TeamName ?? "No Team"  // Manejo de nulos
        };
    }


    public PanelTask ConvertToDomain(PanelTaskDto taskDto)
    {
        if (taskDto == null)
        {
            throw new ArgumentNullException(nameof(taskDto), "TaskDto cannot be null.");
        }

        return new PanelTask()
        {
            TaskTitle = taskDto.Title,
            TaskDescription = taskDto.Description,
            TaskStatus = taskDto.Status,
            TaskPriority = taskDto.Priority,
            TaskExpirationDate = taskDto.ExpirationDate,
            ListComments = null
        };
    }
    
    public string PermanentlyDeleteTask(PanelTask task, User user)
    {
        // Buscar la tarea en el repositorio (puedes buscar por título o un ID único si tienes uno)
        var taskInRepo = _taskRepository.FindByParameter(task.TaskTitle);  // Suponiendo que buscas por título, si tienes un ID es mejor buscar por ID
    
        if (taskInRepo != null)
        {
            // Eliminar la tarea permanentemente del repositorio
            _taskRepository.Remove(taskInRepo);

            // También podrías eliminarla del "BinUser" del usuario si es necesario
            var taskInBin = user.BinUser.Tasks.FirstOrDefault(t => t.TaskTitle == task.TaskTitle);
            if (taskInBin != null)
            {
                user.BinUser.RemoveTask(taskInBin);
            }

            return "Task permanently deleted.";
        }

        return "Task not found for permanent deletion.";
    }
}