using WebApplication1.Domains;

namespace WebApplication1.Repos;

public interface IMatchRepo
{
    Match GetMatch(int matchId);
    void UpdateMatchResult(Match match);
}