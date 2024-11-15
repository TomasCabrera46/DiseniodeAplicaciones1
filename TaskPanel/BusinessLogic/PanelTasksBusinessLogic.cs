using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Dtos;
using Repository;

namespace BusinessLogic;

public class PanelTasksBusinessLogic
{
    private readonly IRepository<PanelTask, string> _taskrepository;
    private readonly PanelBusinessLogic _panelBusinessLogic;
    private readonly IRepository<Panel, string> _panelrepository;
    private readonly IRepository<Team, string> _teamrepository;
    private readonly BinBusinessLogic _binBusinessLogic;
    private readonly IRepository<User, string> _userrepository;


    public PanelTasksBusinessLogic(IRepository<PanelTask, String> panelTaskRepository,
        PanelBusinessLogic panelBusinessLogic,
        IRepository<Panel, String> panelrepository, IRepository<Team, string> teamrepository,
        BinBusinessLogic binBusinessLogic, IRepository<User, string> userrepository)
    {
        _taskrepository = panelTaskRepository;
        _panelBusinessLogic = panelBusinessLogic;
        _panelrepository = panelrepository;
        _teamrepository = teamrepository;
        _binBusinessLogic = binBusinessLogic;
        _userrepository = userrepository;
    }


    public void CreatePanelTaskToPanel(PanelTaskDto taskDto, string panelName, string panelTeamName)
    {
        List<PanelTask> panelTasks = GetAllTasksFromPanel(panelName, panelTeamName);
        if (panelTasks.Any(p =>
                p.TaskTitle.Equals(taskDto.Title, StringComparison.OrdinalIgnoreCase)))
        {
            throw new PanelTaskLogicException(
                $"Title '{taskDto.Title}' is already in use in this panel.");
        }

        taskDto.Status = "active";
        PanelTask task = ConvertToDomain(taskDto);

        // Asignar el panel pero sin asignar un BinId aún
        task.Panel = _panelBusinessLogic.FindByTwoParameters(panelTeamName, panelName);

        // Asegurar que BinId esté en null al crear una nueva tarea
        task.BinId = null;
        task.IsInBin = false;

        _taskrepository.Add(task);
    }


    public void MoveTaskToBin(string taskTitle, User loggedUser)
    {
        Console.WriteLine($"Attempting to move task with title: {taskTitle} to bin");

        // Llama a GetTask con los nombres del panel y equipo si están disponibles
        var task = _taskrepository.FindByParameter(taskTitle);
        if (task == null)
        {
            Console.WriteLine($"Task with title: {taskTitle} not found in repository");
            throw new PanelTaskLogicException("Task not found.");
        }

        _binBusinessLogic.AddTaskToBin(task, loggedUser);
        task.IsInBin = true; 
        _taskrepository.Update(task); 
    }

    public void ReactiveTask(string taskTitle, User loggedUser)
    {
        Console.WriteLine($"Attempting to reactive task with title: {taskTitle} from bin");

        // Llama a GetTask con los nombres del panel y equipo si están disponibles
        var task = _taskrepository.FindByParameter(taskTitle);
        if (task == null)
        {
            Console.WriteLine($"Task with title: {taskTitle} not found in repository");
            throw new PanelTaskLogicException("Task not found.");
        }

        _binBusinessLogic.RemoveTaskFromBin(task, loggedUser);
        task.IsInBin = false;
        _taskrepository.Update(task);
    }
   

    public List<PanelTask> GetAllTasksFromPanel(string name, string teamName)
    {
        List<PanelTask> tasks = _taskrepository.GetList().ToList();
        var filteredTasks = tasks.Where(pt => pt.Panel != null
                                              && pt.Panel.Team != null
                                              && pt.Panel.PanelName.Equals(name, StringComparison.OrdinalIgnoreCase)
                                              && pt.Panel.Team.TeamName.Equals(teamName, StringComparison.OrdinalIgnoreCase))
            .ToList();
        Console.WriteLine($"Tasks found for panel '{name}' and team '{teamName}': {filteredTasks.Count}");
        return filteredTasks;
    }

    public List<PanelTaskDto> GetTasksForPanel(string name, string teamName)
    {
        List<PanelTask> allTasks = GetAllTasksFromPanel(name, teamName);

        List<PanelTask> activeTasks =
            allTasks.FindAll(task => !task.IsInBin && task.TaskExpirationDate >= DateTime.Now.Date);

        return ConvertListToDto(activeTasks);
    }

    public List<PanelTaskDto> GetExpiredTasksForPanel(string name, string teamName)
    {
        List<PanelTask> allTasks = GetAllTasksFromPanel(name, teamName);
        List<PanelTask> activeTasks = allTasks.FindAll(task => task.TaskExpirationDate < DateTime.Now.Date);
        return ConvertListToDto(activeTasks);
    }

    public void ModifyPanelTask(User user, PanelTaskDto taskDto, string panelName, string panelTeamName,
        string originalTitle)
    {
        List<PanelTask> panelTasks = GetAllTasksFromPanel(panelName, panelTeamName);
        PanelTask taskToModify = GetTask(panelName, panelTeamName, originalTitle);
        if (taskToModify.TaskTitle != taskDto.Title && panelTasks.Any(p =>
                p.TaskTitle.ToLower().Equals(taskDto.Title.ToLower(), StringComparison.OrdinalIgnoreCase)))
        {
            throw new PanelTaskLogicException(
                $"Title '{taskDto.Title}' is already in use in this panel.");
        }


        taskToModify.TaskTitle = taskDto.Title;
        taskToModify.TaskDescription = taskDto.Description;
        taskToModify.TaskPriority = taskDto.Priority;
        if (taskDto.ExpirationDate != taskDto.ExpirationDate)
        {
            taskDto.ExpirationDate = taskDto.ExpirationDate;
        }
        taskToModify.EstimateTime = taskDto.EstimateTime;
        taskToModify.RealTime = taskDto.RealTime;
        _taskrepository.Update(taskToModify);
    }

    public void DeletePanelTask(User loggedUser, string panelName, string panelTeamName, string taskTitle, bool confirmed)
    {
        Console.WriteLine($"Attempting to delete task with title: {taskTitle}");

        // Utiliza GetTask para obtener una búsqueda precisa
        PanelTask panelTask = GetTask(panelName, panelTeamName, taskTitle);
        if (panelTask == null)
        {
            throw new PanelTaskLogicException("Task to delete was not found.");
        }

        if (_binBusinessLogic.IsBinFull(loggedUser))
        {
            if (confirmed)
            {
                _taskrepository.Remove(panelTask);
            }
            else
            {
                throw new PanelTaskLogicException("Bin is full");
            }
        }
        else
        {
            MoveTaskToBin(taskTitle, loggedUser);
        }
    }


        public PanelTask GetTask(string panelName, string teamName, string title)
        {
            // Realiza la consulta directamente a la base de datos en lugar de usar GetList
            var task = _taskrepository.GetList()
                .Where(t => t.TaskTitle.Equals(title, StringComparison.OrdinalIgnoreCase) &&
                            t.Panel != null &&
                            t.Panel.PanelName.Equals(panelName, StringComparison.OrdinalIgnoreCase) &&
                            t.Panel.Team != null &&
                            t.Panel.Team.TeamName.Equals(teamName, StringComparison.OrdinalIgnoreCase))
                .FirstOrDefault();

            if (task == null)
            {
                throw new PanelTaskLogicException("Task to delete was not found.");
            }

            return task;
        }


    public PanelTaskDto GetTaskForFront(string panelName, string teamName, string title)
    {
        PanelTask task = GetTask(panelName, teamName, title);
        return ConvertToDto(task);
    }

    public List<PanelTaskDto> ConvertListToDto(List<PanelTask> list)
    {
        List<PanelTaskDto> dtos = new List<PanelTaskDto>();
        foreach (var panelTask in list)
        {
            PanelTaskDto panelTaskDto = ConvertToDto(panelTask);
            dtos.Add(panelTaskDto);
        }
        return list.Select(task => ConvertToDto(task)).ToList();
    }

    public PanelTaskDto ConvertToDto(PanelTask task)
    {
        if (task == null)
        {
            throw new ArgumentNullException(nameof(task), "TeamDto can not be null.");
        }

        return new PanelTaskDto()
        {
            Title = task.TaskTitle,
            Description = task.TaskDescription,
            Status = task.TaskStatus,
            Priority = task.TaskPriority,
            ExpirationDate = task.TaskExpirationDate,
            EstimateTime = task.EstimateTime,
            RealTime = task.RealTime,
            PanelName = task.Panel.PanelName,
            PanelTeam = task.Panel.Team.TeamName
        };
    }

    public PanelTask ConvertToDomain(PanelTaskDto taskDto)
    {
        if (taskDto == null)
        {
            throw new ArgumentNullException(nameof(taskDto), "TeamDto can not be null.");
        }

        return new PanelTask()
        {
            TaskTitle = taskDto.Title,
            TaskDescription = taskDto.Description,
            TaskStatus = taskDto.Status,
            TaskPriority = taskDto.Priority,
            TaskExpirationDate = taskDto.ExpirationDate, 
            EstimateTime = taskDto.EstimateTime,
            RealTime = taskDto.RealTime,
            BinId = null, 
            IsInBin = false
        };
    }
}