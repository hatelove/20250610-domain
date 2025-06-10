namespace WebApplication1.Domains;

public class MatchScores
{
    private string _matchScores;

    public MatchScores(string matchScores)
    {
        _matchScores = matchScores;
    }

    public void AwayGoal()
    {
        _matchScores += "A";
    }

    public string GetDisplayResult()
    {
        var homeScores = _matchScores.Count(c => c == 'H');
        var awayScores = _matchScores.Count(c => c == 'A');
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