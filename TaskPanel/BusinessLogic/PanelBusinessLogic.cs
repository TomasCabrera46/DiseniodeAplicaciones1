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

   
    
    public PanelBusinessLogic(IRepository<Panel,String> panelRepository, UsersBusinessLogic userBusinessLogic, IRepository<Team,String> teamRepository)
    {
        _panelrepository = panelRepository;
        _userBusinessLogic = userBusinessLogic;
        _teamrepository = teamRepository;
    }
    
    
    public void CreatePanelToTeam(Panel newPanel, User user, Team team)
    {
        _userBusinessLogic.CheckPermissionsAdmin(user);
        if (!team.ListUser.Contains(user))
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
        var panels = _panelrepository.GetList();

        return panels.FirstOrDefault(p => 
            p.PanelTeam.TeamName.ToLower() == teamOriginal.ToLower() && 
            p.PanelName.ToLower() == nameOriginal.ToLower());
    }

    public void UpdatePanel(User requester, PanelDto panel, string teamOriginal, string nameOriginal)
    {
        _userBusinessLogic.CheckPermissionsAdmin(requester);
            Panel panelToModify = FindByTwoParameters(teamOriginal,nameOriginal);
        teamToModify.TeamDescription = teamDto.Description;
        teamToModify.MaxUsers = teamDto.MaxUsers;
        teamToModify.ListUser = CreateListUsers(members);
    }

}