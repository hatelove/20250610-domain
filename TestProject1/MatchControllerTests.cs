using FluentAssertions;
using WebApplication1.Controllers;
using WebApplication1.Enums;

namespace TestProject1;

[TestFixture]
public class MatchControllerTests
{
    [Test]
    public void home_goal_when_0_to_0_at_first_half()
    {
        var matchController = new MatchController();
        var displayResult = matchController.UpdateMatchScores(91, MatchEvent.HomeGoal );
        displayResult.Should().Be("1:0 (First Half)");
    }
}