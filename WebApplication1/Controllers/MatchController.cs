using WebApplication1.Enums;

namespace WebApplication1.Controllers;

public class MatchController
{
    public string UpdateMatchScores(int matchId, MatchEvent homeGoal)
    {
        var homeScores = "1";
        var awayScores = "0";
        return $"{homeScores}:{awayScores} (First Half)";
    }
}