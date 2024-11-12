using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Dtos;
using Repository;

namespace BusinessLogic;

public class BinBusinessLogic
{
    private readonly IRepository<PanelTask, string> _taskrepository;
    private readonly IRepository<Bin, string> _binrepository;

    public BinBusinessLogic(IRepository<PanelTask,string> taskrepository, IRepository<Bin,string> binrepository)
    {
        _taskrepository = taskrepository;
        _binrepository = binrepository;
    }
    
    public bool IsBinFull(User user)
    {
        if (user == null)
        {
            throw new ArgumentNullException(nameof(user), "User cannot be null.");
        }

        // Aquí asumimos que estás accediendo a `user.Bin` u otras propiedades relacionadas.
        if (user.binUser == null)
        {
            throw new InvalidOperationException("User's bin is not initialized.");
        }

        // Suponiendo que estás verificando si `Bin` tiene capacidad máxima
        return user.binUser.CantAct >= user.binUser.CantMax;
    }

    public void AddTaskToBin(PanelTask task, User user)
    {
        if (user == null)
        {
            throw new ArgumentNullException(nameof(user), "User cannot be null.");
        }

        var userBin = user.binUser;
        if (userBin == null)
        {
            Console.WriteLine($"Error: El Bin {user.binUser.Id} del usuario {user.Name} no está asignado.");
            throw new InvalidOperationException("El Bin del usuario no está asignado.");

        }

        // Verifica si el Bin realmente existe en el repositorio
        Console.WriteLine($"Verificando existencia del Bin con ID: {userBin.Id}");
        if (!_binrepository.Exists(userBin.Id.ToString()))
        {
            Console.WriteLine("Error: El Bin del usuario no existe en el repositorio.");
            throw new InvalidOperationException("El Bin del usuario no existe en el repositorio.");
        }

        // Verifica si el Bin tiene espacio disponible
        if (userBin.CantAct >= userBin.CantMax)
            throw new BinLogicException("La papelera está llena.");

        Console.WriteLine("Asignando tarea al Bin...");
        task.BinId = userBin.Id;
        task.IsInBin = true;
        _taskrepository.Update(task);

        // Incrementar el contador y actualizar el Bin en el repositorio
        userBin.CantAct++;
        _binrepository.Update(userBin);

        Console.WriteLine("Tarea asignada al Bin exitosamente.");
    }




    public void DeleteTask(PanelTaskDto taskDto, User loggedUser)
    {
        if (loggedUser == null) throw new BinLogicException("Usuario no válido.");

        var userBin = loggedUser.binUser;
        if (userBin.Tasks == null)
            throw new BinLogicException("La papelera del usuario no contiene tareas.");

        // Buscar la tarea en el bin
        var taskInBin = userBin.Tasks.FirstOrDefault(t =>
            t.TaskTitle != null &&
            string.Equals(t.TaskTitle, taskDto.Title, StringComparison.OrdinalIgnoreCase) &&
            t.Panel?.PanelName == taskDto.PanelName);

        if (taskInBin != null)
        {
            // Eliminar la tarea del bin y actualizar el contador
            userBin.RemoveTask(taskInBin);
            userBin.CantAct--;

            // Reflejar el cambio en el repositorio
            _taskrepository.Remove(taskInBin);
        }
        else
        {
            throw new BinLogicException("Tarea no encontrada en la papelera.");
        }
    }



    public List<PanelTaskDto> GetUserBinTasks(User loggedUser)
    {
        if (loggedUser == null)
        {
            throw new BinLogicException("Please sign in.");
        }

        // Asegura la carga de `Panel` al obtener las tareas
        var taskss = _taskrepository.GetList();
            var tasks = taskss
            .Where(t => t.IsInBin && t.BinId == loggedUser.binUser.Id)
            .ToList();

        if (!tasks.Any())
        {
            throw new BinLogicException("The Bin is empty.");
        }

        return ConvertListToDto(tasks);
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