using FluentAssertions;
using NSubstitute;
using WebApplication1.Controllers;
using WebApplication1.Domains;
using WebApplication1.Repos;

namespace TestProject1;

[TestFixture]
public class MatchControllerTests
{
    [Test]
    public void query_match_result_when_0_to_0_at_first_half()
    {
        var matchRepo = NSubstitute.Substitute.For<IMatchRepo>();
        var matchController = new MatchController(matchRepo);
        matchRepo.GetMatch(91).Returns(new Match()
        {
            Id = 91,
            MatchResult = new MatchResult(""),
        });
        var queryMatchResult = matchController.QueryMatchResult(91);
        queryMatchResult.Should().Be("0:0 (First Half)");
    }
}