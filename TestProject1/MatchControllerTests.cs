using FluentAssertions;
using NSubstitute;
using WebApplication1.Controllers;
using WebApplication1.CustomExceptions;
using WebApplication1.Domains;
using WebApplication1.Enums;
using WebApplication1.Repositories;

namespace TestProject1;

[TestFixture]
public class MatchControllerTests
{
    private readonly int _defaultMatchId = 91;
    private MatchController _matchController;
    private IMatchRepo _matchRepo = null!;

    [SetUp]
    public void SetUp()
    {
        _matchRepo = Substitute.For<IMatchRepo>();
        _matchController = new MatchController(_matchRepo);
    }

    [Test]
    public void home_goal_when_0_to_0_at_first_half()
    {
        GivenMatchScores("");

        var displayResult = _matchController.UpdateMatchScores(_defaultMatchId, MatchEvent.HomeGoal);

        displayResult.Should().Be("1:0 (First Half)");
        ShouldUpdateNewScoresToRepo("H");
    }

    [Test]
    public void away_goal_when_0_to_0_at_first_half()
    {
        GivenMatchScores("");

        var displayResult = _matchController.UpdateMatchScores(_defaultMatchId, MatchEvent.AwayGoal);

        displayResult.Should().Be("0:1 (First Half)");
        ShouldUpdateNewScoresToRepo("A");
    }

    [Test]
    public void next_period_when_0_to_1_at_first_half()
    {
        GivenMatchScores("A");

        var displayResult = _matchController.UpdateMatchScores(_defaultMatchId, MatchEvent.NextPeriod);

        displayResult.Should().Be("0:1 (Second Half)");
        ShouldUpdateNewScoresToRepo("A;");
    }

    [Test]
    public void home_goal_when_1_to_1_at_second_half()
    {
        GivenMatchScores("HA;");

        var displayResult = _matchController.UpdateMatchScores(_defaultMatchId, MatchEvent.HomeGoal);

        displayResult.Should().Be("2:1 (Second Half)");
        ShouldUpdateNewScoresToRepo("HA;H");
    }

    [Test]
    public void cancel_home_goal_succeed_when_1_to_1_at_first_half()
    {
        GivenMatchScores("AH");

        var displayResult = _matchController.UpdateMatchScores(_defaultMatchId, MatchEvent.CancelHomeGoal);

        displayResult.Should().Be("0:1 (First Half)");
        ShouldUpdateNewScoresToRepo("A");
    }

    [Test]
    public void cancel_home_goal_succeed_when_1_to_1_at_second_half()
    {
        GivenMatchScores("AH;");

        var displayResult = _matchController.UpdateMatchScores(_defaultMatchId, MatchEvent.CancelHomeGoal);

        displayResult.Should().Be("0:1 (Second Half)");
        ShouldUpdateNewScoresToRepo("A;");
    }

    [Test]
    public void cancel_home_goal_fail_when_1_to_2_at_first_half()
    {
        GivenMatchScores("AHA");

        Action action = () => _matchController.UpdateMatchScores(_defaultMatchId, MatchEvent.CancelHomeGoal);
        action.Should().Throw<UpdateMatchScoreException>()
            .Where(exception => exception.MatchEvent == MatchEvent.CancelHomeGoal
                                && exception.MatchScores == "AHA");
    }

    [Test]
    public void cancel_home_goal_fail_when_1_to_2_at_second_half()
    {
        GivenMatchScores("AHA;");

        Action action = () => _matchController.UpdateMatchScores(_defaultMatchId, MatchEvent.CancelHomeGoal);
        action.Should().Throw<UpdateMatchScoreException>()
            .Where(exception => exception.MatchEvent == MatchEvent.CancelHomeGoal
                                && exception.MatchScores == "AHA;");
    }

    private void ShouldUpdateNewScoresToRepo(string newMatchScores)
    {
        _matchRepo.Received(1).UpdateMatchScores(Arg.Is<Match>(match =>
            match.MatchScores.GetMatchScores() == newMatchScores));
    }

    private void GivenMatchScores(string matchScores)
    {
        _matchRepo.GetMatch(_defaultMatchId).Returns(new Match()
        {
            Id = _defaultMatchId,
            MatchScores = new MatchScores(matchScores) //"" means 0:0
        });
    }
}