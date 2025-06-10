using WebApplication1.Enums;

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
        var awayScores = _matchScores.Count(c => c == 'A');
        return $"{homeScores}:{awayScores} (First Half)";
    }

    public string GetMatchScores()
    {
        return _matchScores;
    }

    public void UpdateBy(MatchEvent matchEvent)
    {
        switch (matchEvent)
        {
            case MatchEvent.HomeGoal:
                HomeGoal();
                break;
            case MatchEvent.AwayGoal:
                AwayGoal();
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(matchEvent), matchEvent, null);
        }
    }

    private void AwayGoal()
    {
        _matchScores += "A";
    }

    private void HomeGoal()
    {
        _matchScores += "H";
    }
}