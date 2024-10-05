using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Domain.ExceptionsDomain;
using Repository;

namespace BusinessLogic;

public class PanelBusinessLogic
{
    private readonly IRepository<Panel,string> _panelrepository;
    private readonly UsersBusinessLogic _userBusinessLogic;
    private readonly IRepository<Team,string> _teamrepository;

   
    
    public PanelBusinessLogic(IRepository<Panel,String> panelRepository, UsersBusinessLogic userBusinessLogic, IRepository<Team,String> teamRepository)
    {
        _panelrepository = panelRepository;
        _userBusinessLogic = userBusinessLogic;
        _teamrepository = teamRepository;
    }
    
    
    public void CreatePanelToTeam(Panel newPanel, User user, Team team)
    {
        if (!team.ListUser.Contains(user) && !_userBusinessLogic.CheckPermissionsAdmin(user))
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

    
    public void DeletePanelFromTeam(Panel panelToDelete, User user, Team team)
    {
        if (!team.ListPanel.Contains(panelToDelete))
        {
            throw new PanelLogicException("El panel no pertenece al equipo.");
        }

        if (panelToDelete.CreatorUser != user && !_userBusinessLogic.CheckPermissionsAdmin(user))
        {
            throw new UserLogicException("Solo el creador del panel o un administrador del sistema pueden eliminar este panel.");
        }

        team.ListPanel.Remove(panelToDelete);
        _panelrepository.Remove(panelToDelete);
        _teamrepository.Update(team);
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