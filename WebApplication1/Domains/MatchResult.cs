using WebApplication1.Enums;
using WebApplication1.Exceptions;

namespace WebApplication1.Domains;

public class MatchResult
{
    private string _matchResult;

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

    public string GetResult()
    {
        return _matchResult;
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
            case MatchEvent.HomeCancel:
                HomeCancel();
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(matchEvent), matchEvent, null);
        }
    }

    private void AwayGoal()
    {
        _matchResult += "A";
    }

    private void HomeCancel()
    {
        var isSecondHalf = false;
        if (_matchResult.EndsWith(";"))
        {
            _matchResult = _matchResult[..^1];
            isSecondHalf = true;
        }

        if (_matchResult.EndsWith("H"))
        {
            _matchResult = _matchResult[..^1];
            _matchResult += isSecondHalf ? ";" : "";
        }
        else
        {
            throw new UpdateMatchResultException()
            {
                MatchEvent = MatchEvent.HomeCancel,
                OriginalMatchResult = _matchResult
            };
        }
    }

    private void HomeGoal()
    {
        _matchResult += "H";
    }

    private void NextPeriod()
    {
        _matchResult += ";";
    }
}