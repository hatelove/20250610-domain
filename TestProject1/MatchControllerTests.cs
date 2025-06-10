using FluentAssertions;
using NSubstitute;
using WebApplication1.Controllers;
using WebApplication1.Domains;
using WebApplication1.Enums;
using WebApplication1.Repositories;

namespace TestProject1;

[TestFixture]
public class MatchControllerTests
{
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

        var displayResult = _matchController.UpdateMatchScores(91, MatchEvent.HomeGoal);

        displayResult.Should().Be("1:0 (First Half)");
        ShouldUpdateNewScoresToRepo("H");
    }

    [Test]
    public void away_goal_when_0_to_0_at_first_half()
    {
        GivenMatchScores("");

        var displayResult = _matchController.UpdateMatchScores(91, MatchEvent.AwayGoal);

        displayResult.Should().Be("0:1 (First Half)");
        ShouldUpdateNewScoresToRepo("A");
    }

    [Test]
    public void next_period_when_0_to_1_at_first_half()
    {
        GivenMatchScores("A");

        var displayResult = _matchController.UpdateMatchScores(91, MatchEvent.NextPeriod);

        displayResult.Should().Be("0:1 (Second Half)");
        ShouldUpdateNewScoresToRepo("A;");
    }

    private void ShouldUpdateNewScoresToRepo(string newMatchScores)
    {
        _matchRepo.Received(1).UpdateMatchScores(Arg.Is<Match>(match =>
            match.MatchScores.GetMatchScores() == newMatchScores));
    }

    private void GivenMatchScores(string matchScores)
    {
        _matchRepo.GetMatch(91).Returns(new Match()
        {
            Id = 91,
            MatchScores = new MatchScores(matchScores) //"" means 0:0
        });
    }
}