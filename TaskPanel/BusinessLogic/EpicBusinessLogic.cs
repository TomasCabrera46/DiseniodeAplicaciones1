using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Domain.ExceptionsDomain;
using Repository;
using Dtos;
using Microsoft.EntityFrameworkCore;

namespace BusinessLogic;

public class EpicBusinessLogic
{
    private readonly SessionBusinessLogic _sessionBusinessLogic;
    private readonly PanelBusinessLogic _panelBusinessLogic;
    private readonly IRepository<Epic, int> _epicRepository;
    private readonly IRepository<Panel, string> _panelrepository;
    private readonly PanelTasksBusinessLogic _panelTasksBusinessLogic;


    public EpicBusinessLogic(
        SessionBusinessLogic sessionBusinessLogic,
        IRepository<Epic, int> epicRepository,
        PanelBusinessLogic panelBusinessLogic,
        IRepository<Panel, string> panelrepository, PanelTasksBusinessLogic panelTasksBusinessLogic)
    {
        _sessionBusinessLogic = sessionBusinessLogic;
        _epicRepository = epicRepository;
        _panelBusinessLogic = panelBusinessLogic;
        _panelrepository = panelrepository;
        _panelTasksBusinessLogic = panelTasksBusinessLogic;
    }

    public void CreateEpic(EpicDto newEpic)
    {
        if (newEpic == null)
        {
            throw new EpicLogicException("Epic can not be null");
        }

        User loggedUser = _sessionBusinessLogic.GetSessionUser();
        if (loggedUser == null)
        {
            throw new EpicLogicException("User is not logged in.");
        }

        Panel panel = _panelrepository.FindById(newEpic.PanelId ?? 0);
        if (panel == null)
        {
            throw new EpicLogicException("Could not find Panel");
        }

        if (_epicRepository.GetList().Any(e =>
                e.Title.Equals(newEpic.Title.ToLower(), StringComparison.OrdinalIgnoreCase) && e.Panel.Id == panel.Id))
        {
            throw new EpicLogicException(
                $"An epic with the title '{newEpic.Title}' already exists in the panel '{panel.PanelName}'.");
        }

        Epic epic = ConvertToDomain(newEpic);
        if (!loggedUser.IsAdmin && !panel.Team.Users.Contains(loggedUser))
        {
            throw new EpicLogicException(
                "Only users that belong to the team or are administrators can create a panel.");
        }

        _epicRepository.Add(epic);
    }

    public List<EpicDto> GetAllEpicsForPanel(int panelId)
    {
        List<Epic> epics = _epicRepository.GetList()
            .Where(e => e.PanelId == panelId)
            .ToList();
        return ConvertListToDto(epics);
    }

    public (int, int) GetEpicEfforts(int epicId)
    {
        Epic epic = _epicRepository.FindById(epicId);
        int estimateTime = 0;
        int realTime = 0;
        foreach (var panelTask in epic.PanelTasks)
        {
            estimateTime += panelTask.EstimateTime;
            realTime += panelTask.RealTime;
        }

        return (estimateTime, realTime);
    }

    public EpicDto GetEpic(int id)
    {
        Epic epic = _epicRepository.FindById(id);
        return ConvertToDto(epic);
    }

    public void DeleteEpicFromPanel(int epicId)
    {
        Epic epic = _epicRepository.FindById(epicId);

        if (epic == null)
        {
            throw new EpicLogicException($"Could not find epic by id: {epicId}.");
        }

        User loggedUser = _sessionBusinessLogic.GetSessionUser();
        if (!loggedUser.IsAdmin && epic.Panel.Team.Users.Contains(loggedUser))
        {
            throw new EpicLogicException("Only administrator or team members can delete an epic.");
        }

        //desasociar tareas
        _epicRepository.Remove(epic);
    }

    public void ModifyEpic(EpicDto epicDto)
    {
        User loggedUser = _sessionBusinessLogic.GetSessionUser();
        if (loggedUser == null)
        {
            throw new EpicLogicException("User is not logged in.");
        }
        
        if (epicDto.Id == null || epicDto.Id < 1)
        {
            throw new EpicLogicException("The id of the epic can not be null or less than 1");
        }

        if (epicDto.PanelId == null || epicDto.PanelId < 1)
        {
            throw new EpicLogicException("The id of the panel can not be null or less than 1");
        }

        Epic epicDtoToModify = _epicRepository.FindById(epicDto.Id ?? 0);

        if (!loggedUser.IsAdmin && !epicDtoToModify.Panel.Team.Users.Contains(loggedUser))
        {
            throw new UnauthorizedAccessException("Only administrators or group members can update an Epic.");
        }

        Epic checkedInputs = ConvertToDomain(epicDto);
        epicDtoToModify.Title = checkedInputs.Title;
        epicDtoToModify.Description = checkedInputs.Description;
        epicDtoToModify.Priority = checkedInputs.Priority;
        epicDtoToModify.ExpirationDate = checkedInputs.ExpirationDate;
        _epicRepository.Update(epicDtoToModify);
    }

    public List<PanelTaskDto> GetTasksForEpic(int id, bool isEpic)
    {
        int panelId = id;
        int epicId = 0;
        if (isEpic)
        {
            Epic epic = _epicRepository.FindById(id);
            panelId = epic.PanelId;
            epicId = id;
        }
        List<PanelTask> allTasks = _panelTasksBusinessLogic.GetAllTasksFromPanel(panelId);
        List<PanelTask> activeTasks = allTasks.FindAll(task => task.EpicId == null || task.EpicId == epicId);
        return _panelTasksBusinessLogic.ConvertListToDto(activeTasks);
    }

    public List<EpicDto> ConvertListToDto(List<Epic> _epics)
    {
        List<EpicDto> _epicsDto = new List<EpicDto>();
        foreach (var epic in _epics)
        {
            _epicsDto.Add(ConvertToDto(epic));
        }

        return _epicsDto;
    }

    public Epic ConvertToDomain(EpicDto epicDto)
    {
        if (epicDto == null)
        {
            throw new EpicLogicException("Epic dto can not be null");
        }

        return new Epic
        {
            Title = epicDto.Title,
            Priority = epicDto.Priority,
            Description = epicDto.Description,
            ExpirationDate = epicDto.ExpirationDate ?? DateTime.Now,
            Panel = _panelrepository.FindById(epicDto.PanelId ?? 0),
            PanelTasks = _panelTasksBusinessLogic.FindByIds(epicDto.PanelTasksIds)
        };
    }

    public EpicDto ConvertToDto(Epic epic)
    {
        if (epic == null)
        {
            throw new EpicLogicException("Epic can not be null");
        }

        if (epic.Panel == null)
        {
            throw new Exception("dont get panel");
        }

        return new EpicDto
        {
            Id = epic.Id,
            Title = epic.Title,
            Description = epic.Description,
            Priority = epic.Priority,
            Panel = _panelBusinessLogic.ConvertToDto(epic.Panel),
            PanelId = epic.PanelId,
            ExpirationDate = epic.ExpirationDate,
            PanelTasksIds = epic.PanelTasks.Select(pt => pt.Id).ToList(),
            PanelTasks = _panelTasksBusinessLogic.ConvertListToDto(epic.PanelTasks)
        };
    }
}