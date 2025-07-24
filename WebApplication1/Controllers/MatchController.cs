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
}