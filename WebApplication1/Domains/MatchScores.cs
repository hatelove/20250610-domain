using WebApplication1.CustomExceptions;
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
        var half = _matchScores.Contains(';') ? "Second" : "First";
        return $"{homeScores}:{awayScores} ({half} Half)";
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
            case MatchEvent.NextPeriod:
                NextPeriod();
                break;
            case MatchEvent.CancelHomeGoal:
                CancelHomeGoal();
                break;
            case MatchEvent.None:
            default:
                throw new ArgumentOutOfRangeException(nameof(matchEvent), matchEvent, null);
        }
    }

    private void AwayGoal()
    {
        _matchScores += "A";
    }

    private void CancelHomeGoal()
    {
        var hasRemovedSemicolon = false;
        var originalMatchScores = _matchScores;
        if (originalMatchScores.EndsWith(';'))
        {
            originalMatchScores = originalMatchScores[..^1];
            hasRemovedSemicolon = true;
        }

        if (!originalMatchScores.EndsWith("H"))
        {
            throw new UpdateMatchScoreException()
            {
                MatchEvent = MatchEvent.CancelHomeGoal,
                MatchScores = _matchScores,
            };
        }

        _matchScores = originalMatchScores[..^1] + (hasRemovedSemicolon ? ";" : "");
    }

    private void HomeGoal()
    {
        _matchScores += "H";
    }

    private void NextPeriod()
    {
        _matchScores += ";";
    }
}