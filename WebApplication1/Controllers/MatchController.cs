using WebApplication1.Enums;
using WebApplication1.Repos;

namespace WebApplication1.Controllers;

public class MatchController
{
    private readonly IMatchRepo _matchRepo;

    public MatchController(IMatchRepo matchRepo)
    {
        _matchRepo = matchRepo;
    }

    public string QueryMatchResult(int matchId)
    {
        var match = _matchRepo.GetMatch(matchId);
        return match.MatchResult.GetDisplayResult();
    }

    public string UpdateMatchResult(int matchId, MatchEvent matchEvent)
    {
        var match = _matchRepo.GetMatch(matchId);
        if (matchEvent == MatchEvent.HomeGoal)
        {
            match.MatchResult.HomeGoal();
        }
        else
        {
            match.MatchResult.AwayGoal();
        }
        _matchRepo.UpdateMatchResult(match);
        return match.MatchResult.GetDisplayResult();
    }
}