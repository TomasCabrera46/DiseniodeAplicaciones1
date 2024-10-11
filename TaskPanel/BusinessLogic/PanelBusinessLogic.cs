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

    public Panel FindByTwoParameters(string teamOriginal, string nameOriginal)
    {
        // Obtener todos los paneles desde el repositorio
        var panels = _panelrepository.GetList();

        // Usar LINQ para buscar el panel
        return panels.FirstOrDefault(p => 
            p.PanelTeam.TeamName.ToLower() == teamOriginal.ToLower() && 
            p.PanelName.ToLower() == nameOriginal.ToLower());
    }
    
    
    public void ModifyPanels(PanelDto panelDto, string? newName, string? newDescription, string? newTeam, 
        User userRequestingChange, string teamOriginal, string nameOriginal)
    {
        // Encontrar el panel que se quiere modificar
        Panel panelToModify = FindByTwoParameters(teamOriginal, nameOriginal);

        // Encontrar el equipo asociado al panel
        Team teamToModify = _teamrepository.FindByParameter(panelDto.Team.Name);

        // Verificar si el usuario tiene permisos administrativos
        bool isAdmin = userRequestingChange.IsAdmin;

        // Verificar si el usuario es miembro del equipo
        bool isMember = teamToModify.ListUser.Contains(userRequestingChange);

        // Verificar si el usuario tiene permiso para modificar el panel (admin o miembro del equipo)
        if (!isAdmin && !isMember)
        {
            throw new UnauthorizedAccessException("El usuario no tiene permisos para modificar este panel.");
        }
        
        // Asumiendo que panelDto.Team.Members es List<UserDto>
        List<string> memberEmails = panelDto.Team.Members.Select(m => m.Email).ToList();

        

        // Si el usuario tiene permisos, proceder a modificar el panel
        panelToModify.PanelTeam.TeamDescription = panelDto.Description;
        panelToModify.PanelTeam.MaxUsers = panelDto.Team.MaxUsers;
        panelToModify.PanelTeam.ListUser = _teamBusinessLogic.CreateListUsers(memberEmails);

        // Si hay más propiedades que deseas modificar (nuevo nombre, descripción, etc.)
        if (!string.IsNullOrEmpty(newName))
        {
            panelToModify.PanelName = newName;
        }

        if (!string.IsNullOrEmpty(newDescription))
        {
            panelToModify.PanelDescription = newDescription;
        }

        if (!string.IsNullOrEmpty(newTeam))
        {
            panelToModify.PanelTeam = _teamrepository.FindByParameter(newTeam);
        }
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