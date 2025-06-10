namespace WebApplication1.Domains;

public class MatchScores
{
    private string _matchScores;

    public MatchScores(string matchScores)
    {
        _matchScores = matchScores;
    }

    public string GetDisplayResult()
    {
        var homeScores = _matchScores.Count(c => c == 'H');
        var awayScores = "0";
        return $"{homeScores}:{awayScores} (First Half)";
    }

    public string GetMatchScores()
    {
        return _matchScores;
    }

    public void HomeGoal()
    {
        _matchScores += "H";
    }
}