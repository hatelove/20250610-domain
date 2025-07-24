namespace WebApplication1.Domains;

public class MatchResult
{
    private readonly string _matchResult;

    public MatchResult(string matchResult)
    {
        _matchResult = matchResult;
    }

    public string GetDisplayResult()
    {
        var homeScore = _matchResult.Count(c => c == 'H');
        var awayScore = _matchResult.Count(c => c == 'A');
        var half = _matchResult.Contains(';') ? "Second" : "First";
        return $"{homeScore}:{awayScore} ({half} Half)";
    }
}