using WebApplication1.Domains;
using WebApplication1.Enums;
using WebApplication1.Repositories;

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
        return match.MatchResult.DisplayResult();
    }

    public string UpdateMatchResult(int matchId, MatchEvent matchEvent)
    {
        var match = _matchRepo.GetMatch(matchId);
        match.MatchResult.UpdateBy(matchEvent);
        _matchRepo.UpdateMatchResult(match);
        return match.MatchResult.DisplayResult();
    }
}