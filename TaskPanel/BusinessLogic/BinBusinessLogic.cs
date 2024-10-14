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
    
     // Método para añadir una tarea a la papelera
    public string AddTaskToBin(PanelTask task, User user)
    {
        string ret = string.Empty;

        if (user.BinUser.CantAct < 10)
        {
            user.BinUser.AddTask(task);
            user.BinUser.CantAct++;
            ret = "Task added to the recycle bin.";
        }
        else
        {
            ret = "Maximum capacity reached. The task will be permanently deleted.";
        }

        return ret;
    }

    // Método para eliminar una tarea de la papelera
    public string DeleteTask(PanelTask task, User user)
    {
        string ret = string.Empty;

        // Buscar la tarea en la papelera del usuario por título u otro identificador único
        var taskInBin = user.BinUser.Tasks.FirstOrDefault(t => t.TaskTitle == task.TaskTitle);

        if (taskInBin != null)
        {
            // Elimina la tarea de la papelera
            user.BinUser.RemoveTask(taskInBin);
            user.BinUser.CantAct--;

            // Elimina la tarea también del repositorio de tareas
            var taskInRepo = _taskRepository.FindByParameter(task.TaskTitle);  // Encuentra la tarea en el repositorio
            if (taskInRepo != null)
            {
                _taskRepository.Remove(taskInRepo);  // Eliminar la tarea del repositorio
            }

            ret = "Task removed from the recycle bin and repository.";
        }
        else
        {
            ret = "Task not found in the recycle bin.";
        }

        return ret;
    }



    // Método para obtener las tareas de la papelera en formato DTO
    public List<PanelTaskDto> GetUserBinTasks(User loggedUser)
    {
        // Verificar si el usuario tiene tareas en su papelera
        if (loggedUser.BinUser.Tasks.Count == 0)
        {
            throw new Exception("La papelera está vacía.");
        }

        // Convertir las tareas a DTO y devolverlas
        return ConvertListToDto(loggedUser.BinUser.Tasks.ToList());
    }

    // Convierte una lista de tareas de dominio a DTO
    public List<PanelTaskDto> ConvertListToDto(List<PanelTask> list)
    {
        return list.Select(task => ConvertToDto(task)).ToList();
    }

    // Convierte una tarea de dominio a DTO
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


    // Convierte un DTO a una tarea de dominio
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
}