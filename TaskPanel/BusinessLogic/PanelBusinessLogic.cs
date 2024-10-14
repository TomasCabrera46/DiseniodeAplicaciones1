using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Domain.ExceptionsDomain;
using Repository;
using Dtos;

namespace BusinessLogic;

public class PanelBusinessLogic
{
    private readonly IRepository<Panel, string> _panelrepository;
    private readonly UsersBusinessLogic _userBusinessLogic;
    private readonly IRepository<Team, string> _teamrepository;
    private readonly TeamsBusinessLogic _teamBusinessLogic;
    //private readonly BinBusinessLogic _binBusinessLogic;

    public PanelBusinessLogic(IRepository<Panel, String> panelRepository, UsersBusinessLogic userBusinessLogic,
        IRepository<Team, String> teamRepository,
        TeamsBusinessLogic teamBusinessLogic /*,BinBusinessLogic binBusinessLogic*/)
    {
        _panelrepository = panelRepository;
        _userBusinessLogic = userBusinessLogic;
        _teamBusinessLogic = teamBusinessLogic;
        _teamrepository = teamRepository;
        //_binBusinessLogic = binBusinessLogic;
    }


    public void CreatePanelToTeam(PanelDto newPanel, User user)
    {
        _userBusinessLogic.CheckPermissionsAdmin(user);
        if (!team.ListUser.Contains(user) && !user.IsAdmin)
        {
            throw new PanelLogicException("Could not find team for Panel");
        }

        if (team.ListPanel.Any(p =>
                p.PanelName.ToLower().Equals(newPanel.TeamName.ToLower(), StringComparison.OrdinalIgnoreCase)))
        {
            throw new PanelLogicException(
                $"Name already exists for team '{newPanel.TeamName}'.");
        }

        newPanel.Creator = user;
        Panel panelNew = ConvertToDomain(newPanel);
        if (team.ListUser.Contains(user))
        {
            _panelrepository.Add(panelNew);
        }
        else
        {
            try
            {
                _userBusinessLogic.CheckPermissionsAdmin(user);
                _panelrepository.Add(panelNew);
            }
            catch (Exception e)
            {
                throw new PanelLogicException(
                    "Only users that belong to the team or are administrators can create a panel.");
            }
        }
    }

    public List<PanelDto> GetAllPanelsForUserDto(User loggedUser)
    {
        List<Panel> panels = _panelrepository.GetList().ToList();
        try
        {
            _userBusinessLogic.CheckPermissionsAdmin(loggedUser);
        }
        catch (Exception e)
        {
            List<TeamDto> teams = _teamBusinessLogic.GetTeamsForUser(loggedUser);
            panels = panels
                .Where(p => teams.Any(t => t.Name.Equals(p.PanelTeam.TeamName, StringComparison.OrdinalIgnoreCase)))
                .ToList();
        }

        return ConvertListToDto(panels);
    }

    public PanelDto GetPanel(string name, string teamName)
    {
        Panel panel = FindByTwoParameters(teamName, name);
        return ConvertToDto(panel);
    }

    public void DeletePanelFromTeam(User user, string panelName, string panelTeamName)
    
    public List<Panel> GetPanelsForTeam(Team team, User user)
    {
        List<Panel> _panels = new List<Panel>();

        try
        {
            _userBusinessLogic.CheckPermissionsAdmin(user);
        }
        catch (Exception e)
        {
            throw new UnauthorizedAccessException("User does not have permission to view panels for this team.", e);
        }

        var panels = _panelrepository.GetList().ToList();

        _panels = panels.Where(p => p.PanelTeam.TeamName != null && 
                                    p.PanelTeam.TeamName.Equals(team.TeamName, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return _panels;
    }
    
    

    public string DeletePanelFromTeam(Panel panelToDelete, User user, bool permanent)
    {
        Panel panel = FindByTwoParameters(panelName, panelTeamName);
        if (panel == null)
        {
            throw new PanelLogicException($"No panel by name: {panelName} was found.");
        }

        if (!user.IsAdmin && panel.CreatorUser.EmailAddress.ToLower() != user.EmailAddress.ToLower())
        {
            throw new PanelLogicException("Only administrators or the creator of a panel can delete one.");
        }

        _panelrepository.Remove(panel);
    }

    public Panel FindByTwoParameters(string teamOriginal, string nameOriginal)
    {
        var panels = _panelrepository.GetList();

        return panels.FirstOrDefault(p =>
            p.PanelTeam.TeamName.ToLower() == teamOriginal.ToLower() &&
            p.PanelName.ToLower() == nameOriginal.ToLower());
    }

    public void ModifyPanels(PanelDto panelDto, User userRequestingChange, string teamOriginal, string nameOriginal)
    {
        Panel panelToModify = FindByTwoParameters(teamOriginal, nameOriginal);
        Team teamToModify = _teamrepository.FindByParameter(teamOriginal);
        bool isAdmin = userRequestingChange.IsAdmin;
        bool isMember = teamToModify.ListUser.Contains(userRequestingChange);
        if (!isAdmin && !isMember)
        {
            throw new UnauthorizedAccessException("Only administrators or group members can update a Panel.");
        }

        Team team = _teamBusinessLogic.FindByParameter(panelDto.TeamName);
        panelToModify.PanelName = panelDto.Name;
        panelToModify.PanelTeam = team;
        panelToModify.PanelDescription = panelDto.Description;
    }


    public List<PanelDto> ConvertListToDto(List<Panel> _panels)
    {
        List<PanelDto> _panelsDto = new List<PanelDto>();
        foreach (var panel in _panels)
        {
            _panelsDto.Add(ConvertToDto(panel));
        }

        return _panelsDto;
    }

    public Panel ConvertToDomain(PanelDto dto)
    {
        if (dto == null)
        {
            throw new PanelLogicException("Panel dto can not be null");
        }

        Console.WriteLine($"name: {dto.Name}");
        return new Panel
        {
            PanelName = dto.Name,
            PanelDescription = dto.Description,
            CreatorUser = dto.Creator,
            ListPanelTask = null,
            PanelTeam = _teamBusinessLogic.FindByParameter(dto.TeamName)
        };
    }

    public PanelDto ConvertToDto(Panel domain)
    {
        if (domain == null)
        {
            throw new PanelLogicException("Panel can not be null");
        }

        return new PanelDto
        {
            Name = domain.PanelName,
            Description = domain.PanelDescription,
            Creator = domain.CreatorUser,
            Team = _teamBusinessLogic.ConvertToDto(domain.PanelTeam),
            TeamName = domain.PanelTeam.TeamName
        };
    }
}