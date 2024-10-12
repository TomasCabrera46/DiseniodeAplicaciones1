using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Dtos;
using Repository;

namespace BusinessLogic;

public class PanelTasksBusinessLogic
{
    private readonly IRepository<PanelTask, string> _taskrepository;
    private readonly PanelBusinessLogic _panelBusinessLogic;
    private readonly IRepository<Panel,string> _panelrepository;
    private readonly IRepository<Team,string> _teamrepository;
    //private readonly BinBusinessLogic _binBusinessLogic;

//    public List<PanelTask> TareasVencidas { get; private set; } = new List<PanelTask>(); */
    
    public PanelTasksBusinessLogic(IRepository<PanelTask,String> panelTaskRepository, PanelBusinessLogic panelBusinessLogic, 
        IRepository<Panel,String> panelrepository , IRepository<Team,string> teamrepository/*, BinBusinessLogic binBusinessLogic*/ )
    {
        _taskrepository = panelTaskRepository;
        _panelBusinessLogic = panelBusinessLogic;
        _panelrepository = panelrepository;
        _teamrepository = teamrepository;
        //_binBusinessLogic = binBusinessLogic;
    }


    public void CreatePanelTaskToPanel(PanelTaskDto taskDto, string panelName, string panelTeamName)
    {
        List <PanelTask> panelTasks = GetAllTasksFromPanel(panelName, panelTeamName);
        if (panelTasks.Any(p =>
                p.TaskTitle.ToLower().Equals(taskDto.Title.ToLower(), StringComparison.OrdinalIgnoreCase)))
        {
            throw new PanelTaskLogicException(
                $"Title '{taskDto.Title}' is already in use in this panel.");
        }

        taskDto.Status = "active";
        PanelTask task = ConvertToDomain(taskDto);
        //task.Panel = getPanel
        _taskrepository.Add(task);
    }

    public string DeletePanelTask(PanelTask taskToDelete, User user, bool permanent)
    {
        string errorMesagge = string.Empty;
        if (user.BinUser.CantAct < user.BinUser.CantMax || permanent)
        {
            Panel panel = _panelrepository.GetList().FirstOrDefault(p => p.ListPanelTask.Contains(taskToDelete));
            Team team = _teamrepository.GetList().FirstOrDefault(t => t.ListPanel.Contains(panel));
            bool isAdmin = user.IsAdmin;
            bool contentUser = team.ListUser.Contains(user);

            if (!contentUser && !isAdmin)
            {
                errorMesagge = "The user no have permission to delete this panelTask";
            }

            if (errorMesagge == string.Empty)
            {
                panel.ListPanelTask.Remove(taskToDelete);
                _taskrepository.Remove(taskToDelete);
            }

            if (!permanent)
            {
                //_binBusinessLogic.AddTaskToBin(taskToDelete, user);
            }

            _panelrepository.Update(panel);
        }
        else
        {
            errorMesagge = "You cannot delete this panelTask, the capacity is full";
        }

        return errorMesagge;
    }

    public List<PanelTask> GetAllTasksFromPanel(string name, string teamName)
    {
        List<PanelTask> x = _taskrepository.GetList().ToList();
        return x.Where(pt => pt.Panel != null
                             && pt.Panel.PanelTeam != null
                             && pt.Panel.PanelName.Equals(name, StringComparison.OrdinalIgnoreCase)
                             && pt.Panel.PanelTeam.TeamName.Equals(teamName, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public void ModifyPanelTask(User user, PanelTask panelTask, Panel panelToModify, string? newTitle = null,
        string? newDescription = null)
    {
        if (!panelToModify.ListPanelTask.Contains(panelTask))
        {
            throw new PanelTaskLogicException("The task does not belong to the specified panel.");
        }

        Team team = _teamrepository.GetList().FirstOrDefault(t => t.ListPanel.Contains(panelToModify));

        if (team == null)
        {
            throw new PanelTaskLogicException("The panel does not exist in the team.");
        }

        bool userInTheTeam = team.ListUser.Any(u => u.EmailAddress == user.EmailAddress);
        bool userAdmin = user.IsAdmin;

        if (!userInTheTeam && !userAdmin)
        {
            throw new PanelTaskLogicException("The user does not have permissions to modify this task.");
        }

        if (!string.IsNullOrEmpty(newTitle) &&
            !newTitle.Equals(panelTask.TaskTitle, StringComparison.OrdinalIgnoreCase))
        {
            if (panelToModify.ListPanelTask.Any(t =>
                    t.TaskTitle.ToLower().Equals(newTitle.ToLower(), StringComparison.OrdinalIgnoreCase)))
            {
                throw new PanelTaskLogicException($"A task with title '{newTitle}' already exists in this panel.");
            }

            panelTask.TaskTitle = newTitle;
        }

        if (!string.IsNullOrEmpty(newDescription))
        {
            panelTask.TaskDescription = newDescription;
        }

        _taskrepository.Update(panelTask);
        _panelrepository.Update(panelToModify);
    }

    public List<PanelTaskDto> ConvertListToDto(List<PanelTask> list)
    {
        List<PanelTaskDto> listDtos = new List<PanelTaskDto>();
        foreach (var task in list)
        {
            listDtos.Add(ConvertToDto(task));
        }
        return listDtos;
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
            PanelName = task.Panel.PanelName,
            PanelTeam = task.Panel.PanelTeam.TeamName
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
            ListComments = null
        };
    }
}