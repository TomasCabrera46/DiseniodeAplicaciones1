using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Dtos;
using Repository;

namespace BusinessLogic;

public class BinBusinessLogic
{
    private readonly IRepository<PanelTask, string> _taskrepository;
    private readonly IRepository<Bin, string> _binrepository;
    private readonly SessionBusinessLogic _sessionBusinessLogic;

    public BinBusinessLogic(IRepository<PanelTask,string> taskrepository, IRepository<Bin,string> binrepository, SessionBusinessLogic sessionBusinessLogic)
    {
        _taskrepository = taskrepository;
        _binrepository = binrepository;
        _sessionBusinessLogic = sessionBusinessLogic;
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

        // Obtener la papelera del usuario directamente desde el repositorio
        var userBin = _binrepository.FindByParameter(user.EmailAddress);

        if (userBin == null)
        {
            throw new InvalidOperationException("El Bin del usuario no existe en el repositorio.");
        }

        // Verifica si el Bin tiene espacio disponible
        if (userBin.CantAct >= userBin.CantMax)
            throw new BinLogicException("La papelera está llena.");

        // Asignar la tarea al Bin
        task.BinId = userBin.Id;
        task.IsInBin = true;
        _taskrepository.Update(task);

        // Incrementar el contador y actualizar el Bin en el repositorio
        userBin.CantAct++;
        _binrepository.Update(userBin);
        _sessionBusinessLogic.RefreshSessionUser();

    }





    public void DeleteTask(PanelTaskDto taskDto, User loggedUser)
    {
        if (loggedUser == null) throw new BinLogicException("Usuario no válido.");

        // Cargar el `Bin` del usuario desde el repositorio
        var userBin = _binrepository.FindByParameter(loggedUser.EmailAddress);
        if (userBin == null || userBin.Tasks == null)
            throw new BinLogicException("La papelera del usuario no contiene tareas.");

        // Buscar la tarea en el bin actualizado
        var taskInBin = userBin.Tasks.FirstOrDefault(t =>
            t.TaskTitle != null &&
            string.Equals(t.TaskTitle, taskDto.Title, StringComparison.OrdinalIgnoreCase) &&
            t.Panel?.PanelName == taskDto.PanelName);

        if (taskInBin != null)
        {
            // Eliminar la tarea y actualizar el contador en el `Bin`
            userBin.RemoveTask(taskInBin);
            userBin.CantAct--;

            // Actualizar `Bin` y eliminar la tarea en el repositorio
            _binrepository.Update(userBin);
            _taskrepository.Remove(taskInBin);

            // Refrescar la sesión para actualizar el usuario y el bin en memoria
            _sessionBusinessLogic.RefreshSessionUser();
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
        List<PanelTask> taskss = _taskrepository.GetList().ToList();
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