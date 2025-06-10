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
    [Test]
    public void home_goal_when_0_to_0_at_first_half()
    {
        var matchRepo = Substitute.For<IMatchRepo>();
        var matchController = new MatchController(matchRepo);

        matchRepo.GetMatch(91).Returns(new Match()
        {
            Id = 91,
            MatchScores = new MatchScores("") //"" means 0:0
        });
        var displayResult = matchController.UpdateMatchScores(91, MatchEvent.HomeGoal);
        displayResult.Should().Be("1:0 (First Half)");
        matchRepo.Received(1).UpdateMatchScores(Arg.Is<Match>(match =>
            match.MatchScores.GetMatchScores() == "H"));
    }
}