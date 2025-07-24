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
        return "0:0 (First Half)";
    }
}