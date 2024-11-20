using System.Text.RegularExpressions;
using Domain.ExceptionsDomain;

namespace Domain;

public class Panel
{
    private String? _panelName;
    private String? _panelDescription;
  //  private User? _creatorUser;
   // private Team? _panelTeam;
    private Match? _matchPanelName;
    private Match? _matchPanelDescription;
    private static readonly Regex RegexPanelName = new Regex(@"^(?=.{1,100}$)[a-zA-ZÀ-ÿ][a-zA-ZÀ-ÿ\s]*$");

    public int Id { get; set; }
    
    public int TeamId { get; set; }
    public virtual Team Team { get; set; }
    
    public int? CreatorUserId { get; set; }
    
    public virtual User? CreatorUser { get; set; }
    
    public virtual List<PanelTask> Tasks { get; set; }
    public virtual List<Epic> Epics { get; set; }

    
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

    /*public User CreatorUser
    {
        get { return _creatorUser; }
        set
        {
            if (value == null)
                throw new PanelException("The panel must have a creator user");
            ValidatePanelCreator(value);
            _creatorUser = value;
        }
    }*/
    
    /*public Team PanelTeam
    {
        get { return Team; }
        set => Team = value ?? throw new PanelException("The panel must have a team associated");
    }*/
    

    public Panel()
    {
        Tasks = new List<PanelTask>();

    }
    
    public Panel(string panelName, string panelDescription, User creatorPanelUser, Team panelTeam,List<PanelTask> panelTasks)
    {
        PanelName = panelName;
        PanelDescription = panelDescription;
        ValidatePanelCreator(creatorPanelUser);
        CreatorUser = creatorPanelUser;
        Tasks = new List<PanelTask>();

        
    }
    
    private void ValidatePanelName(String panelName)
    {
        _matchPanelName = RegexPanelName.Match(panelName);
        if (panelName == "") 
            throw new PanelException("The panel name can not be empty");
    }
    
    private void ValidatePanelDescription(String panelDescription)
    {
        _matchPanelDescription = RegexPanelName.Match(panelDescription);
        if (panelDescription == "") 
            throw new PanelException("The panel description can not be empty");
    }

    private void ValidatePanelCreator(User creatorUser)
    {

        if (Team != null && (!Team.Users.Contains(creatorUser) && creatorUser.Rol != "administrator"))
        {
           throw new PanelException("The creator user does not belong to the assigned team.");
        }
    }

   
}