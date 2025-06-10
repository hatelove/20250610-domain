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

    public string UpdateMatchScores(int matchId, MatchEvent homeGoal)
    {
        var match = _matchRepo.GetMatch(matchId);
        match.MatchScores.HomeGoal();
        _matchRepo.UpdateMatchScores(match);
        return match.MatchScores.GetDisplayResult();
    }
}