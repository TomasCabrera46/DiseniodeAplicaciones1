using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Dtos;
using Repository;

namespace BusinessLogic;

public class PanelTasksBusinessLogic
{
    private readonly IRepository<PanelTask, string> _taskrepository;
    private readonly IRepository<Panel, string> _panelrepository;
    private readonly BinBusinessLogic _binBusinessLogic;
    private readonly SessionBusinessLogic _sessionBusinessLogic;


    public PanelTasksBusinessLogic(IRepository<PanelTask, String> panelTaskRepository,
        IRepository<Panel, String> panelrepository, BinBusinessLogic binBusinessLogic,
        SessionBusinessLogic sessionBusinessLogic)
    {
        _taskrepository = panelTaskRepository;
        _panelrepository = panelrepository;
        _binBusinessLogic = binBusinessLogic;
        _sessionBusinessLogic = sessionBusinessLogic;
    }


    public void CreatePanelTaskToPanel(PanelTaskDto taskDto)
    {
        if (taskDto == null)
        {
            throw new PanelTaskLogicException("Task can not be null.");
        }

        if (taskDto.PanelId < 1)
        {
            throw new PanelTaskLogicException("Panel ID can not be less than 1.");
        }

        List<PanelTask> panelTasks = GetAllTasksFromPanel(taskDto.PanelId);
        if (panelTasks.Any(p =>
                p.TaskTitle.Equals(taskDto.Title, StringComparison.OrdinalIgnoreCase)))
        {
            throw new PanelTaskLogicException(
                $"Title '{taskDto.Title}' is already in use in this panel.");
        }

        taskDto.Status = "active";
        PanelTask task = ConvertToDomain(taskDto);
        task.Panel = _panelrepository.FindById(taskDto.PanelId);
        task.BinId = null;
        task.IsInBin = false;

        _taskrepository.Add(task);
    }


    public void MoveTaskToBin(int id, User loggedUser)
    {
        Console.WriteLine($"Attempting to move task with id: {id} to bin");

        // Llama a GetTask con los nombres del panel y equipo si están disponibles
        var task = _taskrepository.FindById(id);
        if (task == null)
        {
            Console.WriteLine($"Task with id: {id} not found in repository");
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


    public List<PanelTask> GetAllTasksFromPanel(int id)
    {
        List<PanelTask> tasks = _taskrepository.GetList().ToList();
        var filteredTasks = tasks.Where(pt => pt.Panel != null
                                              && pt.Panel.Team != null
                                              && pt.Panel.Id == id).ToList();
        Console.WriteLine($"Tasks found for panel '{id}': {filteredTasks.Count}");
        return filteredTasks;
    }

    public List<PanelTaskDto> GetTasksForPanel(int id)
    {
        List<PanelTask> allTasks = GetAllTasksFromPanel(id);

        List<PanelTask> activeTasks =
            allTasks.FindAll(task => !task.IsInBin && task.TaskExpirationDate >= DateTime.Now.Date && !task.Finished);

        return ConvertListToDto(activeTasks);
    }

    public List<PanelTask> FindByIds(List<int> ids)
    {
        if (ids == null || !ids.Any())
        {
            throw new ArgumentException("The list of IDs cannot be null or empty.", nameof(ids));
        }

        return _taskrepository.GetList()
            .Where(task => ids.Contains(task.Id) && !task.IsInBin && task.TaskExpirationDate >= DateTime.Now.Date)
            .ToList();
    }


    public List<PanelTaskDto> GetExpiredTasksForPanel(int id)
    {
        List<PanelTask> allTasks = GetAllTasksFromPanel(id);
        List<PanelTask> activeTasks = allTasks.FindAll(task => task.TaskExpirationDate < DateTime.Now.Date && !task.Finished);
        return ConvertListToDto(activeTasks);
    }
    
    public List<PanelTaskDto> GetFinishedTasksForPanel(int id)
    {
        List<PanelTask> allTasks = GetAllTasksFromPanel(id);
        List<PanelTask> activeTasks = allTasks.FindAll(task => task.Finished);
        return ConvertListToDto(activeTasks);
    }

    public void ModifyPanelTask(User user, PanelTaskDto taskDto, int taskId)
    {
        PanelTask taskToModify = GetTask(taskId);
        List<PanelTask> panelTasks = GetAllTasksFromPanel(taskToModify.Panel.Id);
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
        taskToModify.Finished = taskDto.Finished ?? false;
        _taskrepository.Update(taskToModify);
    }

    public void DeletePanelTask(int id,
        bool confirmed)
    {
        PanelTask panelTask = GetTask(id);
        User user = _sessionBusinessLogic.GetSessionUser();
        if (panelTask == null)
        {
            throw new PanelTaskLogicException("Task to delete was not found.");
        }

        if (!user.IsAdmin && panelTask.Panel.Team.Users.Contains(user))
        {
            throw new PanelTaskLogicException("Only administrator or team members can delete panel tasks.");
        }

        if (_binBusinessLogic.IsBinFull(user))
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
            MoveTaskToBin(id, user);
        }
    }


    public PanelTask GetTask(int id)
    {
        var task = _taskrepository.FindById(id);
        if (task == null)
        {
            throw new PanelTaskLogicException("Task to delete was not found.");
        }

        return task;
    }


    public PanelTaskDto GetTaskForFront(int id)
    {
        PanelTask task = GetTask(id);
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
            Id = task.Id,
            Title = task.TaskTitle,
            Description = task.TaskDescription,
            Status = task.TaskStatus,
            Priority = task.TaskPriority,
            ExpirationDate = task.TaskExpirationDate,
            EstimateTime = task.EstimateTime,
            RealTime = task.RealTime,
            PanelName = task.Panel.PanelName,
            PanelTeam = task.Panel.Team.TeamName,
            Finished = task.Finished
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