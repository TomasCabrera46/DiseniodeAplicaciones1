using System.Text.RegularExpressions;
using Domain.ExceptionsDomain;

namespace Domain;

public class Panel
{
    private String? _panelName;
    private String? _panelDescription;
    private User? _creatorUser;
    private Team? _panelTeam;
    private Match? _matchPanelName;
    private Match? _matchPanelDescription;
    private static readonly Regex RegexPanelName = new Regex(@"^(?=.{1,100}$)[a-zA-ZÀ-ÿ][a-zA-ZÀ-ÿ\s]*$");
    private static readonly Regex RegexPanelDescription = new Regex(@"^(?=.{1,50}$)[a-zA-ZÀ-ÿ0-9.,\s]*$");

    public string? PanelName
    {
        get {return _panelName;}
        set
        {
            if (value == null)
                throw new PanelException("Panel name cannot be null");
            ValidatePanelName(value);
            _panelName = value;
        }
    }
    
    public string? PanelDescription
    {
        get { return _panelDescription; }
        set
        {
            if (value == null)
                throw new PanelException("The description can not be null");
            ValidatePanelDescription(value);
            _panelDescription = value;
        }
    }

    public User CreatorUser
    {
        get { return _creatorUser; }
        set
        {
            if (value == null)
                throw new PanelException("The panel must have a creator user");
            if (_panelTeam == null)
                throw new PanelException("The panel's team has not been set.");
            ValidatePanelCreator(value);
            _creatorUser = value;
        }
    }
    
    public Team PanelTeam
    {
        get { return _panelTeam; }
        set
        {
            if (value == null)
                throw new PanelException("The panel must have a team associated");
            _panelTeam = value;
        }
    }
    
    public Panel()
    {
        
    }
    
    public Panel(string panelName)
    {
        PanelName = panelName;
    }
    
    public Panel(string panelName, string panelDescription):this(panelName)
    {
        PanelDescription = panelDescription;
    }
    
    public Panel(string panelName, string panelDescription, User creatorUser, Team panelTeam):this(panelName,panelDescription)
    {
        PanelTeam = panelTeam;
        CreatorUser = creatorUser;
        ValidatePanelCreator(creatorUser);
    }
    /*public Panel(string panelName, string panelDescription, User creatorUser, Team panelTeam):this(panelName,panelDescription,creatorUser)
    {
        PanelTeam = panelTeam;
    }*/
    
    private void ValidatePanelName(String panelName)
    {
        _matchPanelName = RegexPanelName.Match(panelName);
        if (panelName == "") throw new PanelException("The panel name can not be empty");
    }
    
    private void ValidatePanelDescription(String panelDescription)
    {
        _matchPanelDescription = RegexPanelDescription.Match(panelDescription);
        if (panelDescription == "") throw new TeamException("The panel description can not be empty");
    }

    private void ValidatePanelCreator(User creatorUser)
    {
        if (_panelTeam == null)
        {
            throw new PanelException("The panel's team has not been set.");
        }

        // Comprueba si el usuario creador pertenece a la lista de miembros del equipo
        if (!_panelTeam.ListUser.Contains(creatorUser))
        {
           throw new PanelException("The creator user does not belong to the assigned team.");
        }
    }

    public void ModifyPanels(string? newName, string? newDescription, User newCreatorUser, Team newTeam)
    {
        if (newName != null)
        {
            ValidatePanelName(newName);
            PanelName = newName;
        }
        if (newDescription != null)
        {
            ValidatePanelDescription(newDescription);
            PanelDescription = newDescription;
        }
        if (newTeam == null)
            throw new PanelException("The team cannot be null");

        if (!newTeam.ListUser.Contains(newCreatorUser))
            throw new PanelException("The new creator user does not belong to the assigned team");
        
        PanelTeam = newTeam;
        CreatorUser = newCreatorUser;
    }
}