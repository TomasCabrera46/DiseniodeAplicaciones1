using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Domain.ExceptionsDomain;
using Repository;
using Dtos;

namespace BusinessLogic;

public class PanelBusinessLogic
{
    private readonly IRepository<Panel,string> _panelrepository;
    private readonly UsersBusinessLogic _userBusinessLogic;
    private readonly IRepository<Team,string> _teamrepository;
    private readonly BinBusinessLogic _binBusinessLogic;

   
    
    public PanelBusinessLogic(IRepository<Panel,String> panelRepository, UsersBusinessLogic userBusinessLogic, IRepository<Team,String> teamRepository, BinBusinessLogic binBusinessLogic)
    {
        _panelrepository = panelRepository;
        _userBusinessLogic = userBusinessLogic;
        _teamrepository = teamRepository;
        _binBusinessLogic = binBusinessLogic;
    }
    
    
    public void CreatePanelToTeam(Panel newPanel, User user, Team team)
    {
        _userBusinessLogic.CheckPermissionsAdmin(user);
        if (!team.ListUser.Contains(user) && !user.IsAdmin)
        {
            throw new UserLogicException("Solo los usuarios que pertenecen al equipo o los administradores del sistema pueden crear un panel.");
        }
        if (team.ListPanel.Any(p => p.PanelName.ToLower().Equals(newPanel.PanelName.ToLower(), StringComparison.OrdinalIgnoreCase)))
        {
            throw new PanelLogicException($"Ya existe un panel con el nombre '{newPanel.PanelName}' en este equipo.");
        }
        team.ListPanel.Add(newPanel);
        _panelrepository.Add(newPanel);

        _teamrepository.Update(team);
    }

    public List<PanelDto> GetAllDto(User loggedUser)
    {
        /*if (!team.ListUser.Contains(user) && !_userBusinessLogic.CheckPermissionsAdmin(user))
        {
            throw new UserLogicException("Solo los usuarios que pertenecen al equipo o los administradores del sistema pueden crear un panel.");
        }
        if (team.ListPanel.Any(p => p.PanelName.ToLower().Equals(newPanel.PanelName.ToLower(), StringComparison.OrdinalIgnoreCase)))
        {
            throw new PanelLogicException($"Ya existe un panel con el nombre '{newPanel.PanelName}' en este equipo.");
        }
        team.ListPanel.Add(newPanel);
        _panelrepository.Add(newPanel);

        _teamrepository.Update(team);*/
        return null;
    }
    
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
        string errorMesagge = string.Empty;
        if (user.BinUser.CantAct < user.BinUser.CantMax || permanent)
        {    
            Team team = _teamrepository.GetList().FirstOrDefault(t => t.ListPanel.Contains(panelToDelete));
            bool isAdmin = user.IsAdmin;

            if (!isAdmin && panelToDelete.CreatorUser != user)
            {
                errorMesagge = "Solo el creador del panel o un administrador del sistema pueden eliminar este panel.";
            }

            if (errorMesagge == string.Empty)
            {
                team.ListPanel.Remove(panelToDelete);
                _panelrepository.Remove(panelToDelete);
            }
            if (!permanent)
            {
                _binBusinessLogic.AddPanelToBin(panelToDelete, user);
                
            }
            _teamrepository.Update(team);
        }
        else
        {
            errorMesagge = "You cannot delete this panel, the capacity is full";
        }
        return errorMesagge;
    }


    public void ModifyPanels(Panel panelToModify, string? newName, string? newDescription, Team? newTeam,
        User userRequestingChange)
    {
        if (!string.IsNullOrWhiteSpace(newName))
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
        }
    }
}