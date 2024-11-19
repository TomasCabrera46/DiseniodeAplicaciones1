using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Domain.ExceptionsDomain;
using Repository;
using Dtos;
using Microsoft.EntityFrameworkCore;

namespace BusinessLogic;

public class EpicBusinessLogic
{
    private readonly UsersBusinessLogic _userBusinessLogic;
    private readonly SessionBusinessLogic _sessionBusinessLogic;
    private readonly PanelBusinessLogic _panelBusinessLogic;
    private readonly IRepository<Epic, int> _epicRepository;
    private readonly IRepository<Panel, string> _panelrepository;
    private readonly PanelTasksBusinessLogic _panelTasksBusinessLogic;


    public EpicBusinessLogic(UsersBusinessLogic userBusinessLogic,
        SessionBusinessLogic sessionBusinessLogic,
        IRepository<Epic, int> epicRepository,
        PanelBusinessLogic panelBusinessLogic,
        IRepository<Panel, string> panelrepository, PanelTasksBusinessLogic panelTasksBusinessLogic)
    {
        _userBusinessLogic = userBusinessLogic;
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
                e.Title.Equals(newEpic.Title.ToLower(), StringComparison.OrdinalIgnoreCase)&& e.Panel.Id == panel.Id))
        {
            throw new EpicLogicException(
                $"An epic with the title '{newEpic.Title}' already exists in the panel '{panel.PanelName}'.");
        }
        Console.WriteLine("pre convert domain");
        Epic epic = ConvertToDomain(newEpic);
        if (!loggedUser.IsAdmin && !panel.Team.Users.Contains(loggedUser))
        {
            throw new EpicLogicException(
                "Only users that belong to the team or are administrators can create a panel.");
        }
        Console.WriteLine("pre Add");


        _epicRepository.Add(epic);
    }

    public List<EpicDto> GetAllEpicsForPanel(int panelId)
    {
        User loggedUser = _sessionBusinessLogic.GetSessionUser();
        List<Epic> epics = new List<Epic>();
        if (loggedUser.IsAdmin)
        {
            epics = _epicRepository.GetList().ToList();
        }
        else
        {
            List<Panel> panels = _panelrepository.GetList().Where(p => p.Team.Users.Contains(loggedUser)).ToList();
            epics = panels.SelectMany(p => p.Epics).ToList();
        }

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
        Epic epic = _epicRepository.FindByParameter(id);
        return ConvertToDto(epic);
    }

    public void DeleteEpicFromPanel(int epicId)
    {
        Epic epic = _epicRepository.FindByParameter(epicId);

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
        Panel newPanel = _panelBusinessLogic.FindByTwoParameters(epicDto.Panel.Name, epicDto.Panel.Team.Name);
        if (epicDto.Id == null)
        {
            throw new EpicLogicException("The id of the epic can not be null");
        }

        Epic epicDtoToModify = _epicRepository.FindByParameter(epicDto.Id ?? 0);
        if (!loggedUser.IsAdmin && !epicDtoToModify.Panel.Team.Users.Contains(loggedUser))
        {
            throw new UnauthorizedAccessException("Only administrators or group members can update an Epic.");
        }

        Epic checkedInputs = ConvertToDomain(epicDto);
        epicDtoToModify.Id = checkedInputs.Id;
        epicDtoToModify.Title = checkedInputs.Title;
        epicDtoToModify.Description = checkedInputs.Description;
        epicDtoToModify.Priority = checkedInputs.Priority;
        epicDtoToModify.ExpirationDate = checkedInputs.ExpirationDate;
        epicDtoToModify.Panel = newPanel;
        _epicRepository.Update(checkedInputs);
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

        return new EpicDto
        {
            Id = epic.Id,
            Title = epic.Title,
            Description = epic.Description,
            Priority = epic.Priority,
            Panel = _panelBusinessLogic.ConvertToDto(epic.Panel),
            ExpirationDate = epic.ExpirationDate
        };
    }
}