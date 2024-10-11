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


    public PanelBusinessLogic(IRepository<Panel, String> panelRepository, UsersBusinessLogic userBusinessLogic,
        IRepository<Team, String> teamRepository, TeamsBusinessLogic teamBusinessLogic)
    {
        _panelrepository = panelRepository;
        _userBusinessLogic = userBusinessLogic;
        _teamBusinessLogic = teamBusinessLogic;
        _teamrepository = teamRepository;
    }


    public void CreatePanelToTeam(PanelDto newPanel, User user)
    {
        Console.WriteLine($"antes");
        
        Team team = _teamBusinessLogic.FindByParameter(newPanel.TeamName);
        Console.WriteLine($"despues");
        if (team == null)
        {
            throw new PanelLogicException("Could not find team for Panel");
        }
        if (team.ListPanel.Any(p =>
                p.PanelName.ToLower().Equals(newPanel.TeamName.ToLower(), StringComparison.OrdinalIgnoreCase)))
        {
            throw new PanelLogicException(
                $"Name already exists for team '{newPanel.TeamName}'.");
        }
        Console.WriteLine($"name: que ondaaa");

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
        var panels= _panelrepository.GetList().ToList();
        Panel panel = panels.FirstOrDefault(p=>p.PanelName.ToLower().Equals(name.ToLower(), StringComparison.Ordinal) && p.PanelTeam.TeamName.ToLower().Equals(teamName,StringComparison.Ordinal));
        return ConvertToDto(panel);
    }
    public string DeletePanelFromTeam(Panel panelToDelete, User user, bool permanent)
    {
        string errorMesagge = string.Empty;
        if (user.BinUser.CantAct < user.BinUser.CantMax || permanent)
        {
            Team team = _teamrepository.GetList().FirstOrDefault(t => t.ListPanel.Contains(panelToDelete));
            bool isAdmin = user.IsAdmin;

            if (!isAdmin && panelToDelete.CreatorUser != user)
            {
                errorMesagge = "Solo el creador del panel o un administrador del sistema pueden eliminar este panel.";
            }

            team.ListPanel.Remove(panelToDelete);
            _panelrepository.Remove(panelToDelete);
            if (!permanent)
            {
                user.BinUser.AddPanel(panelToDelete);
            }

            _teamrepository.Update(team);
        }
        else
        {
            errorMesagge = "You cannot delete this panel, the capacity is full";
        }

        return errorMesagge;
    }


    public void ModifyPanels(PanelDto panelToModify, string? newName, string? newDescription, Team? newTeam,
        User userRequestingChange)//
    {
        
        /*if (!string.IsNullOrWhiteSpace(newName))
        {
            if (newTeam != null && newTeam.ListPanel.Any(p =>
                    p.PanelName != null && p.PanelName.ToLower()
                        .Equals(newName.ToLower(), StringComparison.OrdinalIgnoreCase)))
            {
                throw new PanelLogicException($"Ya existe un panel con el nombre '{newName}' en este equipo.");
            }

            panelToModify.PanelName = newName;
        }

        if (!string.IsNullOrWhiteSpace(newDescription))
        {
            panelToModify.PanelDescription = newDescription;
        }

        if (newTeam != null)
        {
            if (!panelToModify.PanelTeam.ListUser.Contains(userRequestingChange))
            {
                throw new PanelLogicException("The user requesting the change does not belong to the team");
            }

            panelToModify.PanelTeam = newTeam;

            _teamrepository.Update(newTeam);

            _panelrepository.Update(panelToModify);
        }*/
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