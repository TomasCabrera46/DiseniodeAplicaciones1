using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Dtos;
using Repository;

namespace BusinessLogic;

public class BinBusinessLogic
{
    private readonly IRepository<Bin, string> _binrepository;
    private readonly SessionBusinessLogic _sessionBusinessLogic;
    private readonly IRepository<PanelTask, string> _taskrepository;

    public BinBusinessLogic(IRepository<PanelTask, string> taskrepository, IRepository<Bin, string> binrepository,
        SessionBusinessLogic sessionBusinessLogic)
    {
        _taskrepository = taskrepository;
        _binrepository = binrepository;
        _sessionBusinessLogic = sessionBusinessLogic;
    }

    public bool IsBinFull(User user)
    {
        if (user == null) throw new ArgumentNullException(nameof(user), "User cannot be null.");

        if (user.binUser == null) throw new InvalidOperationException("User's bin is not initialized.");

        return user.binUser.CantAct >= user.binUser.CantMax;
    }

    public void AddTaskToBin(PanelTask task, User user)
    {
        if (user == null) throw new ArgumentNullException(nameof(user), "User cannot be null.");

        var userBin = _binrepository.FindByParameter(user.EmailAddress);

        if (userBin == null) throw new InvalidOperationException("The user's Bin does not exist in the repository.");

        if (userBin.CantAct >= userBin.CantMax)
            throw new BinLogicException("The bin is full.");

        task.BinId = userBin.Id;
        task.IsInBin = true;
        _taskrepository.Update(task);

        userBin.CantAct++;
        _binrepository.Update(userBin);
        _sessionBusinessLogic.RefreshSessionUser();
    }


    public void RemoveTaskFromBin(PanelTask task, User user)
    {
        if (user == null)
        {
            throw new ArgumentNullException(nameof(user), "User cannot be null.");
        }

        var userBin = _binrepository.FindByParameter(user.EmailAddress);

        if (userBin == null)
        {
            throw new InvalidOperationException("The user's Bin does not exist in the repository.");
        }

        if (task.BinId != userBin.Id)
            throw new BinLogicException("The task is not in the user's bin.");

        task.BinId = null;
        task.IsInBin = false;
        _taskrepository.Update(task);

        userBin.CantAct--;
        _binrepository.Update(userBin);
        _sessionBusinessLogic.RefreshSessionUser();
    }


    public void DeleteTask(PanelTaskDto taskDto, User loggedUser)
    {
        if (loggedUser == null) throw new BinLogicException("Invalid user.");

        var userBin = _binrepository.FindByParameter(loggedUser.EmailAddress);
        if (userBin == null || userBin.Tasks == null)
            throw new BinLogicException("The user's bin does not contain any tasks.");

        var taskInBin = userBin.Tasks.FirstOrDefault(t =>
            t.TaskTitle != null &&
            string.Equals(t.TaskTitle, taskDto.Title, StringComparison.OrdinalIgnoreCase) &&
            t.Panel?.PanelName == taskDto.PanelName);

        if (taskInBin != null)
        {
            userBin.RemoveTask(taskInBin);
            userBin.CantAct--;

            _binrepository.Update(userBin);
            _taskrepository.Remove(taskInBin);

            _sessionBusinessLogic.RefreshSessionUser();
        }
        else
        {
            throw new BinLogicException("Task not found in the trash.");
        }
    }


    public List<PanelTaskDto> GetUserBinTasks(User loggedUser)
    {
        if (loggedUser == null) throw new BinLogicException("Please sign in.");

        _sessionBusinessLogic.RefreshSessionUser();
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


    public void DeleteAllTasks(User loggedUser)
    {
        if (loggedUser == null) throw new BinLogicException("Invalid user.");
        
        var userBin = _binrepository.FindByParameter(loggedUser.EmailAddress);
        if (userBin == null || userBin.Tasks == null || !userBin.Tasks.Any())
            throw new BinLogicException("The user's trash contains no tasks.");

        var tasksToDelete = new List<PanelTask>(userBin.Tasks);

        foreach (var task in tasksToDelete)
        {
            var taskDto = new PanelTaskDto
            {
                Title = task.TaskTitle,
                PanelName = task.Panel?.PanelName
            };

            DeleteTask(taskDto, loggedUser);
        }

        userBin.Tasks.Clear();
        userBin.CantAct = 0;

        _binrepository.Update(userBin);
        _sessionBusinessLogic.RefreshSessionUser();
    }

    public List<PanelTaskDto> ConvertListToDto(List<PanelTask> list)
    {
        if (list == null) throw new BinLogicException("Bin is null.");

        var dtos = new List<PanelTaskDto>();
        foreach (var panelTask in list)
        {
            var panelTaskDto = ConvertToDto(panelTask);
            dtos.Add(panelTaskDto);
        }

        return dtos;
    }

    public PanelTaskDto ConvertToDto(PanelTask task)
    {
        if (task == null) throw new ArgumentNullException(nameof(task), "TeamDto can not be null.");

        return new PanelTaskDto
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