using BusinessLogic.ExceptionBusinessLogic;
using Domain;
using Dtos;
using Repository;
using System.Linq;


namespace BusinessLogic;

public class TeamsBusinessLogic
{
    private readonly IRepository<Team, string> _teamrepository;
    private readonly UsersBusinessLogic _userBusinessLogic;
    private readonly IRepository<Panel, string> _panelRepository; 


    public TeamsBusinessLogic(IRepository<Team, String> teamRepository, UsersBusinessLogic userBusinessLogic,
        IRepository<Panel, String> panelRepository)
    {
        _teamrepository = teamRepository;
        _userBusinessLogic = userBusinessLogic;
        _panelRepository = panelRepository;
    }

    public void CreateTeamToRepo(User administrator, TeamDto newTeam, List<string> members) //faltan TESTS
    {
        _userBusinessLogic.CheckPermissionsAdmin(administrator);
        Team team = ConvertDtoToDomain(newTeam, members);
        checkUniqueName(team.TeamName);
        _teamrepository.Add(team);
    }

    public void UpdateTeam(User admin, TeamDto teamDto, List<string> members, string originalName)
    {
        _userBusinessLogic.CheckPermissionsAdmin(admin);
        Team teamToModify = _teamrepository.FindByParameter(originalName);
        teamToModify.TeamName = teamDto.Name;
        teamToModify.TeamDescription = teamDto.Description;
        teamToModify.MaxUsers = teamDto.MaxUsers;
        teamToModify.ListUser = CreateListUsers(members);
    }

    public void checkUniqueName(string name)
    {
        if (_teamrepository.Exists(name.ToLower()))
        {
            throw new TeamLogicException("The Team Name is already use by another team.");
        }
    }

    public (TeamDto, List<string>) getTeamForFront(string name)
    {
        Team team = FindByParameter(name);
        List<string> members = new List<string>();
        if (team != null)
        {
            TeamDto teamDto = ConvertToDto(team);
            foreach (var memberdto in teamDto.Members)
            {
                members.Add(memberdto.Email);
            }

            if (teamDto != null)
            {
                return (teamDto, members);
            }
            else
            {
                throw new TeamLogicException("Could not process team.");
            }
        }
        else
        {
            throw new TeamLogicException("Could not find team.");
        }
    }

    public Team FindByParameter(string name)
    {
        return _teamrepository.FindByParameter(name);
    }


    public User AddUserToTeam(User user, User isAdministrator, Team team)
    {
        _userBusinessLogic.CheckPermissionsAdmin(isAdministrator);
        if (team.ListUser.Any(u =>
                u.EmailAddress.ToLower().Equals(user.EmailAddress.ToLower(), StringComparison.OrdinalIgnoreCase)))
        {
            throw new UserLogicException("El usuario ya está en el equipo.");
        }

        if (team.ListUser.Count < team.MaxUsers)
        {
            team.ListUser.Add(user);
            _teamrepository.Update(team);
            return user;
        }

        return null;
    }

    public List<TeamDto> GetAll(User admin) //faltan TESTS
    {
        _userBusinessLogic.CheckPermissionsAdmin(admin);
        List<Team> teams = _teamrepository.GetList().ToList();
        return ConvertListToDto(teams);
    }


    public void RemoveTeam(TeamDto teamDto, User requester)
    {
        _userBusinessLogic.CheckPermissionsAdmin(requester);
        Team team = FindByParameter(teamDto.Name);
        List<Panel> teamPanels = TeamPanels(team);
        if (teamPanels.Any())
            throw new TeamLogicException("Cannot delete a team if there are panels in this team.");
        _teamrepository.Remove(team);
    }

    public List<Panel> TeamPanels(Team team)
    {
        List<Panel> panels = _panelRepository.GetList().ToList();
        List<Panel> teamPanels = panels.FindAll(p=>p.PanelTeam.TeamName.ToLower().Equals(team.TeamName.ToLower(),StringComparison.Ordinal));
        return teamPanels;
    }
    public List<TeamDto> GetTeamsForUser(User user)
    {
        List<Team> _teams = new List<Team>();
        try
        {
            _userBusinessLogic.CheckPermissionsAdmin(user);
        }
        catch (Exception e)
        {
            var teams = _teamrepository.GetList().ToList();
            _teams = teams.Where(t =>
                    t.ListUser.Any(u => u.EmailAddress.Equals(user.EmailAddress, StringComparison.OrdinalIgnoreCase)))
                .ToList();
        }

        return ConvertListToDto(_teams);
    }

    public void RemoveUserFromTeam(User userToRemove, User isAdmin, Team team)
    {
        _userBusinessLogic.CheckPermissionsAdmin(isAdmin);
        if (!team.ListUser.Contains(userToRemove))
        {
            throw new TeamLogicException("El usuario no es parte del equipo.");
        }

        _teamrepository.Update(team);
        team.ListUser.Remove(userToRemove);
    }

    public List<TeamDto> ConvertListToDto(List<Team> teams) //faltan TESTS
    {
        List<TeamDto> teamDtos = new List<TeamDto>();
        foreach (var team in teams)
        {
            TeamDto temp = ConvertToDto(team);
            teamDtos.Add(temp);
        }

        return teamDtos;
    }

    public TeamDto ConvertToDto(Team team) //faltan TESTS
    {
        if (team == null)
        {
            return null;
        }

        return new TeamDto
        {
            Name = team.TeamName,
            Description = team.TeamDescription,
            CreationDate = team.CreationDate,
            MaxUsers = team.MaxUsers,
            Members = _userBusinessLogic.ConvertListToDto(team.ListUser)
        };
    }

    public Team? ConvertDtoToDomain(TeamDto teamDto, List<string> members) //faltan TESTS
    {
        if (teamDto == null)
        {
            throw new ArgumentNullException(nameof(teamDto), "TeamDto can not be null.");
        }

        return new Team
        {
            TeamName = teamDto.Name,
            TeamDescription = teamDto.Description,
            CreationDate = DateTime.Today,
            MaxUsers = teamDto.MaxUsers,
            ListUser = CreateListUsers(members)
        };
    }

    public List<User> CreateListUsers(List<string> members) //hacer tests
    {
        List<User> users = new List<User>();
        foreach (var email in members)
        {
            User u = _userBusinessLogic.FindUserByEmail(email);
            users.Add(u);
        }

        return users;
    }
}