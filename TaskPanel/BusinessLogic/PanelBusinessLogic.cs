using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Dtos;
using Microsoft.EntityFrameworkCore;
using Repository;

namespace BusinessLogic;

public class PanelBusinessLogic
{
    private readonly IRepository<Panel, string> _panelrepository;
    private readonly TeamsBusinessLogic _teamBusinessLogic;
    private readonly IRepository<Team, string> _teamrepository;
    private readonly UsersBusinessLogic _userBusinessLogic;
    private readonly IRepository<User, string> _userrepository;


    public PanelBusinessLogic(IRepository<Panel, string> panelRepository, UsersBusinessLogic userBusinessLogic,
        IRepository<Team, string> teamRepository,
        TeamsBusinessLogic teamBusinessLogic, IRepository<User, string> usersRepository)
    {
        _panelrepository = panelRepository;
        _userBusinessLogic = userBusinessLogic;
        _teamBusinessLogic = teamBusinessLogic;
        _teamrepository = teamRepository;
        _userrepository = usersRepository;
    }
    


    public void CreatePanelToTeam(PanelDto newPanel, User user)
    {
        var team = _teamBusinessLogic.FindByParameter(newPanel.TeamName);
        if (team == null) throw new PanelLogicException("Could not find team for Panel");

        if (_panelrepository.GetList().Any(p =>
                p.PanelName.ToLower().Equals(newPanel.Name.ToLower(), StringComparison.OrdinalIgnoreCase) &&
                p.Team.TeamName.Equals(newPanel.TeamName, StringComparison.OrdinalIgnoreCase)))
            throw new PanelLogicException(
                $"A panel with the name '{newPanel.Name}' already exists in the team '{newPanel.TeamName}'.");

        var creatorUser =
            _userrepository.FindByParameter(user
                .EmailAddress);

        if (creatorUser == null) throw new PanelLogicException("Creator user not found in the database.");

        newPanel.Creator = creatorUser;
        var panelNew = ConvertToDomain(newPanel);
        if (team.Users.Contains(user))
            _panelrepository.Add(panelNew);
        else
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

    public List<PanelDto> GetAllPanelsForUserDto(User loggedUser)
    {
        var panels = _panelrepository.GetList().ToList();
        try
        {
            _userBusinessLogic.CheckPermissionsAdmin(loggedUser);
        }
        catch (Exception e)
        {
            var teams = _teamBusinessLogic.GetTeamsForUser(loggedUser);
            panels = panels
                .Where(p => teams.Any(t => t.Name.Equals(p.Team.TeamName, StringComparison.OrdinalIgnoreCase)))
                .ToList();
        }

        return ConvertListToDto(panels);
    }

    public PanelDto GetPanel(string name, string teamName)
    {
        var panel = FindByTwoParameters(teamName, name);
        return ConvertToDto(panel);
    }

    public void DeletePanelFromTeam(User user, PanelDto panelDto)
    {
        try
        {
            // Consulta el panel e incluye las tareas
            var panel = FindByTwoParameters(panelDto.TeamName, panelDto.Name);

            if (panel == null)
                throw new PanelLogicException($"No se encontró un panel con el nombre: {panelDto.Name}.");

            // Verificar permisos del usuario
            if (!user.IsAdmin && panel.CreatorUser.EmailAddress.ToLower() != user.EmailAddress.ToLower())
                throw new PanelLogicException("Solo los administradores o el creador del panel pueden eliminarlo.");

            // Verifica si hay tareas asociadas al panel
            if (panel.Tasks.Any())
                throw new PanelLogicException(
                    $"No se puede eliminar el panel {panelDto.Name} porque tiene tareas asociadas.");

            // Si no tiene tareas, eliminar el panel
            _panelrepository.Remove(panel);
        }
        catch (DbUpdateException ex)
        {
            // Captura la excepción específica de base de datos y lanza un error más detallado
            throw new PanelLogicException(
                $"No se puede eliminar el panel {panelDto.Name} porque tiene tareas asociadas.");
        }
    }

    public Panel FindByTwoParameters(string teamOriginal, string nameOriginal)
    {
        var panels = _panelrepository.GetList();

        return panels.FirstOrDefault(p =>
            p.Team != null &&
            !string.IsNullOrEmpty(p.Team.TeamName) &&
            p.PanelName != null &&
            p.Team.TeamName.ToLower() == teamOriginal.ToLower() &&
            p.PanelName.ToLower() == nameOriginal.ToLower());
    }

    public void ModifyPanels(PanelDto panelDto, User userRequestingChange, string teamOriginal, string nameOriginal)
    {
        var panelToModify = FindByTwoParameters(teamOriginal, nameOriginal);
        var teamToModify = _teamrepository.FindByParameter(teamOriginal);
        var isAdmin = userRequestingChange.IsAdmin;
        var isMember = teamToModify.Users.Contains(userRequestingChange);
        if (!isAdmin && !isMember)
            throw new UnauthorizedAccessException("Only administrators or group members can update a Panel.");
        if (panelDto == null)
            throw new PanelLogicException("Panel DTO cannot be null.");
        if (string.IsNullOrEmpty(panelDto.Description))
            throw new PanelLogicException("Panel description cannot be null or empty.");

        var team = _teamBusinessLogic.FindByParameter(panelDto.TeamName);
        panelToModify.PanelName = panelDto.Name;
        Team team = _teamBusinessLogic.FindByParameter(panelDto.TeamName);
        panelToModify.Team = team;
        panelToModify.PanelDescription = panelDto.Description;
        _panelrepository.Update(panelToModify);
    }
    

    public List<PanelDto> ConvertListToDto(List<Panel> _panels)
    {
        var _panelsDto = new List<PanelDto>();
        foreach (var panel in _panels) _panelsDto.Add(ConvertToDto(panel));

        return _panelsDto;
    }

    public Panel ConvertToDomain(PanelDto dto)
    {
        if (dto == null) throw new PanelLogicException("Panel dto can not be null");
        if (string.IsNullOrEmpty(dto.Description))
            throw new PanelLogicException("Panel description cannot be null or empty.");

        Console.WriteLine($"name: {dto.Name}");
        return new Panel
        {
            PanelName = dto.Name,
            PanelDescription = dto.Description,
            CreatorUser = dto.Creator,
            //ListPanelTask = null,
            Team = _teamBusinessLogic.FindByParameter(dto.TeamName)
        };
    }

    public PanelDto ConvertToDto(Panel domain)
    {
        if (domain == null) throw new PanelLogicException("Panel can not be null");

        return new PanelDto
        {
            Name = domain.PanelName,
            Description = domain.PanelDescription,
            Creator = domain.CreatorUser,
            Team = _teamBusinessLogic.ConvertToDto(domain.Team),
            TeamName = domain.Team.TeamName
        };
    }
}