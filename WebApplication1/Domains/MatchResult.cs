namespace WebApplication1.Domains;

public class MatchResult
{
    private readonly string _matchResult;

    public MatchResult(string matchResult)
    {
        _matchResult = matchResult;
    }

    public string DisplayResult()
    {
        var homeScore = _matchResult.Count(c => c == 'H');
        return $"{homeScore}:0 (First Half)";
    }
}