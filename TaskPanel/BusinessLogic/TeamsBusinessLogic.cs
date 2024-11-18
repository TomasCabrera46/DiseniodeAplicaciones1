using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Dtos;
using Repository;

namespace BusinessLogic;

public class TeamsBusinessLogic
{
    private readonly IRepository<Panel, string> _panelRepository;
    private readonly IRepository<Team, string> _teamRepository;
    private readonly UsersBusinessLogic _userBusinessLogic;


    public TeamsBusinessLogic(IRepository<Team, string> teamRepository, UsersBusinessLogic userBusinessLogic,
        IRepository<Panel, string> panelRepository)
    {
        _teamRepository = teamRepository;
        _userBusinessLogic = userBusinessLogic;
        _panelRepository = panelRepository;
    }

    public void CreateTeamToRepo(User administrator, TeamDto newTeam, List<string> members)
    {
        _userBusinessLogic.CheckPermissionsAdmin(administrator);
        var team = ConvertDtoToDomain(newTeam, members);
        CheckUniqueName(team.TeamName);
        _teamRepository.Add(team);
    }

    public void UpdateTeam(User admin, TeamDto teamDto, List<string> members, string originalName)
    {
        _userBusinessLogic.CheckPermissionsAdmin(admin);
        var teamToModify = _teamRepository.FindByParameter(originalName);
        teamToModify.TeamName = teamDto.Name;
        teamToModify.TeamDescription = teamDto.Description;
        teamToModify.MaxUsers = teamDto.MaxUsers;
        teamToModify.Users = CreateListUsers(members);
        _teamRepository.Update(teamToModify);
    }

    public void CheckUniqueName(string name)
    {
        if (_teamRepository.Exists(name.ToLower()))
            throw new TeamLogicException("The Team Name is already use by another team.");
    }

    public (TeamDto, List<string>) GetTeamForFront(string name)
    {
        var team = FindByParameter(name);
        var members = new List<string>();
        if (team != null)
        {
            var teamDto = ConvertToDto(team);
            foreach (var memberdto in teamDto.Members) members.Add(memberdto.Email);

            if (teamDto != null)
                return (teamDto, members);
            throw new TeamLogicException("Could not process team.");
        }

        throw new TeamLogicException("Could not find team.");
    }

    public Team FindByParameter(string name)
    {
        return _teamRepository.FindByParameter(name);
    }

    public List<TeamDto> GetAll(User admin)
    {
        _userBusinessLogic.CheckPermissionsAdmin(admin);
        var teams = _teamRepository.GetList().ToList();
        return ConvertListToDto(teams);
    }


    public void RemoveTeam(TeamDto teamDto, User requester)
    {
        _userBusinessLogic.CheckPermissionsAdmin(requester);
        var team = FindByParameter(teamDto.Name);
        var teamPanels = TeamPanels(team);
        if (teamPanels.Any())
            throw new TeamLogicException("Cannot delete a team if there are panels in this team.");
        _teamRepository.Remove(team);
    }

    public List<Panel> TeamPanels(Team team)
    {
        var panels = _panelRepository.GetList().ToList();
        var teamPanels = panels.FindAll(p =>
            p.Team.TeamName.ToLower().Equals(team.TeamName.ToLower(), StringComparison.Ordinal));
        return teamPanels;
    }

    public List<TeamDto> GetTeamsForUser(User user)
    {
        List<Team> teams;
        if (user.IsAdmin)
            teams = _teamRepository.GetList().ToList();
        else
            teams = _teamRepository.GetList()
                .Where(t => t.Users.Any(u => u.Id == user.Id))
                .ToList();

        return ConvertListToDto(teams);
    }

    public List<TeamDto> ConvertListToDto(List<Team> teams)
    {
        var teamDtos = new List<TeamDto>();
        foreach (var team in teams)
        {
            var temp = ConvertToDto(team);
            teamDtos.Add(temp);
        }

        return teamDtos;
    }

    public TeamDto ConvertToDto(Team team)
    {
        if (team == null) return null;

        return new TeamDto
        {
            Name = team.TeamName,
            Description = team.TeamDescription,
            CreationDate = team.CreationDate,
            MaxUsers = team.MaxUsers,
            Members = _userBusinessLogic.ConvertListToDto(team.Users)
        };
    }

    public Team? ConvertDtoToDomain(TeamDto teamDto, List<string> members)
    {
        if (teamDto == null) throw new ArgumentNullException(nameof(teamDto), "TeamDto can not be null.");

        return new Team
        {
            TeamName = teamDto.Name,
            TeamDescription = teamDto.Description,
            CreationDate = DateTime.Today,
            MaxUsers = teamDto.MaxUsers,
            Users = CreateListUsers(members)
        };
    }

    public List<User> CreateListUsers(List<string> members)
    {
        var users = new List<User>();

        foreach (var email in members)
        {
            var u = _userBusinessLogic.FindUserByEmail(email);


            users.Add(u);
        }

        return users;
    }
}