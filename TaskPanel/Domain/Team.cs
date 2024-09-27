using System.Text.RegularExpressions;
using Domain.ExceptionsDomain;

namespace Domain;

public class Team
{
    private String? _teamName;
    private Match? _matchTeamName;
    private static readonly Regex RegexTeamName = new Regex(@"^(?=.{1,100}$)[a-zA-ZÀ-ÿ][a-zA-ZÀ-ÿ\s]*$");

    public string? TeamName
    {
        get { return _teamName; }
        set
        {
            if (value == null)
                throw new TeamException("The name can not be null");
            ValidateTeamName(value);
            _teamName = value;
        }
    }

    public Team()
    {
        
    }

    public Team(string teamName)
    {
        TeamName = teamName;
    }
    private void ValidateTeamName(String teamName)
    {
        _matchTeamName = RegexTeamName.Match(teamName);
        
        if (teamName == "") throw new UserException("The team name can not be empty");
    }
}