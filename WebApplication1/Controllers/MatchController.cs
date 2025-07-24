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
        return "0:0 (First Half)";
    }
}