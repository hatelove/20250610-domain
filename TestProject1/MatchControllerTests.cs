using FluentAssertions;
using NSubstitute;
using WebApplication1.Controllers;
using WebApplication1.Domains;
using WebApplication1.Enums;
using WebApplication1.Exceptions;
using WebApplication1.Repos;

namespace TestProject1;

[TestFixture]
public class MatchControllerTests
{
    private int _anyMatchId = 91;
    private MatchController _matchController = null!;
    private IMatchRepo _matchRepo = null!;

    [SetUp]
    public void SetUp()
    {
        _matchRepo = NSubstitute.Substitute.For<IMatchRepo>();
        _matchController = new MatchController(_matchRepo);
    }

    [Test]
    public void query_match_result_when_0_to_0_at_first_half()
    {
        GivenMatchResultFromRepo("");
        var queryMatchResult = _matchController.QueryMatchResult(_anyMatchId);
        queryMatchResult.Should().Be("0:0 (First Half)");
    }

    [Test]
    public void query_match_result_when_1_to_0_at_first_half()
    {
        GivenMatchResultFromRepo("H");
        var queryMatchResult = _matchController.QueryMatchResult(_anyMatchId);
        queryMatchResult.Should().Be("1:0 (First Half)");
    }

    [Test]
    public void query_match_result_when_1_to_1_at_first_half()
    {
        GivenMatchResultFromRepo("AH");
        var queryMatchResult = _matchController.QueryMatchResult(_anyMatchId);
        queryMatchResult.Should().Be("1:1 (First Half)");
    }

    [Test]
    public void query_match_result_when_1_to_1_at_second_half()
    {
        GivenMatchResultFromRepo("A;H");
        var queryMatchResult = _matchController.QueryMatchResult(_anyMatchId);
        queryMatchResult.Should().Be("1:1 (Second Half)");
    }

    [Test]
    public void home_goal_when_0_to_0_at_first_half()
    {
        GivenMatchResultFromRepo("");
        var displayResult = _matchController.UpdateMatchResult(_anyMatchId, MatchEvent.HomeGoal);
        displayResult.Should().Be("1:0 (First Half)");
        RepoShouldUpdateMatchResult("H");
    }

    [Test]
    public void away_goal_when_1_to_0_at_first_half()
    {
        GivenMatchResultFromRepo("H");
        var displayResult = _matchController.UpdateMatchResult(_anyMatchId, MatchEvent.AwayGoal);
        displayResult.Should().Be("1:1 (First Half)");
        RepoShouldUpdateMatchResult("HA");
    }

    [Test]
    public void next_period_when_1_to_0_at_first_half()
    {
        GivenMatchResultFromRepo("H");
        var displayResult = _matchController.UpdateMatchResult(_anyMatchId, MatchEvent.NextPeriod);
        displayResult.Should().Be("1:0 (Second Half)");
        RepoShouldUpdateMatchResult("H;");
    }

    [Test]
    public void home_cancel_succeed()
    {
        GivenMatchResultFromRepo("H");
        var displayResult = _matchController.UpdateMatchResult(_anyMatchId, MatchEvent.HomeCancel);
        displayResult.Should().Be("0:0 (First Half)");
        RepoShouldUpdateMatchResult("");
    }

    [Test]
    public void home_cancel_succeed_when_second_half()
    {
        GivenMatchResultFromRepo("AHH;");
        var displayResult = _matchController.UpdateMatchResult(_anyMatchId, MatchEvent.HomeCancel);
        displayResult.Should().Be("1:1 (Second Half)");
        RepoShouldUpdateMatchResult("AH;");
    }

    [Test]
    public void home_cancel_fail()
    {
        GivenMatchResultFromRepo("HA");
        Action action = () => _matchController.UpdateMatchResult(_anyMatchId, MatchEvent.HomeCancel);
        action.Should().Throw<UpdateMatchResultException>()
            .Where(exception => exception.MatchEvent == MatchEvent.HomeCancel)
            .Where(exception => exception.OriginalMatchResult == "HA");
    }


    private void RepoShouldUpdateMatchResult(string expected)
    {
        _matchRepo.Received(1)
            .UpdateMatchResult(Arg.Is<Match>(match => match.MatchResult.GetResult() == expected));
    }

    private void GivenMatchResultFromRepo(string matchResult)
    {
        _matchRepo.GetMatch(_anyMatchId).Returns(new Match()
        {
            Id = _anyMatchId,
            MatchResult = new MatchResult(matchResult),
        });
    }
}