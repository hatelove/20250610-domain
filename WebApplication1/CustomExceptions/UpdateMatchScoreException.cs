using WebApplication1.Enums;

namespace WebApplication1.CustomExceptions;

public class UpdateMatchScoreException: Exception
{
    public MatchEvent MatchEvent { get; set; }
    public string MatchScores { get; set; }
}