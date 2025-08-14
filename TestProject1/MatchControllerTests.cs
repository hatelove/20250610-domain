using FluentAssertions;
using NSubstitute;
using WebApplication1.Controllers;
using WebApplication1.Domains;
using WebApplication1.Enums;
using WebApplication1.Exceptions;
using WebApplication1.Repositories;

namespace TestProject1;

[TestFixture]
public class MatchControllerTests
{
    private readonly int _anyMatchId = 91;
    private MatchController _matchController;
    private IMatchRepo? _matchRepo;

    [SetUp]
    public void SetUp()
    {
        _matchRepo = NSubstitute.Substitute.For<IMatchRepo>();
        _matchController = new MatchController(_matchRepo);
    }

    [Test]
    public void query_match_result_when_game_starting()
    {
        GivenMatchResultFromRepo("");
        var queryMatchResult = _matchController.QueryMatchResult(_anyMatchId);
        queryMatchResult.Should().Be("0:0 (First Half)");
    }

    [Test]
    public void query_match_result_when_1_to_0()
    {
        GivenMatchResultFromRepo("H");
        var queryMatchResult = _matchController.QueryMatchResult(_anyMatchId);
        queryMatchResult.Should().Be("1:0 (First Half)");
    }

    [Test]
    public void query_match_result_when_1_to_2()
    {
        GivenMatchResultFromRepo("AHA");
        var queryMatchResult = _matchController.QueryMatchResult(_anyMatchId);
        queryMatchResult.Should().Be("1:2 (First Half)");
    }

    [Test]
    public void query_match_result_when_1_to_2_at_second_half()
    {
        GivenMatchResultFromRepo("A;HA");
        var queryMatchResult = _matchController.QueryMatchResult(_anyMatchId);
        queryMatchResult.Should().Be("1:2 (Second Half)");
    }

    [Test]
    public void home_goal()
    {
        GivenMatchResultFromRepo("");
        var updateMatchResult = _matchController.UpdateMatchResult(_anyMatchId, MatchEvent.HomeGoal);
        updateMatchResult.Should().Be("1:0 (First Half)");
        RepoShouldUpdateMatchResult("H");
    }

    [Test]
    public void away_goal()
    {
        GivenMatchResultFromRepo("H");
        var updateMatchResult = _matchController.UpdateMatchResult(_anyMatchId, MatchEvent.AwayGoal);
        updateMatchResult.Should().Be("1:1 (First Half)");
        RepoShouldUpdateMatchResult("HA");
    }

    [Test]
    public void next_period()
    {
        GivenMatchResultFromRepo("H");
        var updateMatchResult = _matchController.UpdateMatchResult(_anyMatchId, MatchEvent.NextPeriod);
        updateMatchResult.Should().Be("1:0 (Second Half)");
        RepoShouldUpdateMatchResult("H;");
    }

    [Test]
    public void cancel_home_goal_succeed()
    {
        GivenMatchResultFromRepo("H");
        var updateMatchResult = _matchController.UpdateMatchResult(_anyMatchId, MatchEvent.CancelHomeGoal);
        updateMatchResult.Should().Be("0:0 (First Half)");
        RepoShouldUpdateMatchResult("");
    }

    [Test]
    public void cancel_home_goal_succeed_when_second_half()
    {
        GivenMatchResultFromRepo("AH;");
        var updateMatchResult = _matchController.UpdateMatchResult(_anyMatchId, MatchEvent.CancelHomeGoal);
        updateMatchResult.Should().Be("0:1 (Second Half)");
        RepoShouldUpdateMatchResult("A;");
    }

    [Test]
    public void cancel_home_goal_fail()
    {
        GivenMatchResultFromRepo("A");
        Action action = () => _matchController.UpdateMatchResult(_anyMatchId, MatchEvent.CancelHomeGoal);
        action.Should()
            .Throw<UpdateMatchResultException>()
            .Where(exception => exception.MatchEvent == MatchEvent.CancelHomeGoal)
            .Where(exception => exception.OriginalMatchResult == "A");
    }


    private void RepoShouldUpdateMatchResult(string newMatchResult)
    {
        _matchRepo.Received(1)
            .UpdateMatchResult(Arg.Is<Match>(match => match.MatchResult.GetMatchResult() == newMatchResult));
    }

    private void GivenMatchResultFromRepo(string matchResult)
    {
        _matchRepo.GetMatch(_anyMatchId).Returns(new Match()
        {
            Id = _anyMatchId,
            MatchResult = new MatchResult(matchResult)
        });
    }
}