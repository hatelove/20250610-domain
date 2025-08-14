using FluentAssertions;
using NSubstitute;
using WebApplication1.Controllers;
using WebApplication1.Domains;
using WebApplication1.Repositories;

namespace TestProject1;

[TestFixture]
public class MatchControllerTests
{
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
        _matchRepo.GetMatch(91).Returns(new Match()
        {
            Id = 91,
            MatchResult = new MatchResult("")
        });
        var queryMatchResult = _matchController.QueryMatchResult(91);
        queryMatchResult.Should().Be("0:0 (First Half)");
    }

    [Test]
    public void query_match_result_when_1_to_0()
    {
        _matchRepo.GetMatch(91).Returns(new Match()
        {
            Id = 91,
            MatchResult = new MatchResult("H")
        });
        var queryMatchResult = _matchController.QueryMatchResult(91);

        queryMatchResult.Should().Be("1:0 (First Half)");
    }
}