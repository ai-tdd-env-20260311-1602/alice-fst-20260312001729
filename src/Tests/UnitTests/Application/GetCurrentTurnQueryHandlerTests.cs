using Application.Features.Game.Queries.GetCurrentTurn;
using Infrastructure.Persistence;
using Xunit;

namespace UnitTests.Application;

public class GetCurrentTurnQueryHandlerTests
{
    [Fact]
    public void Handle_ValidGame_ReturnsCorrectTurnDto()
    {
        var repository = new GameRepository();
        var game = repository.Create();
        var handler = new GetCurrentTurnQueryHandler(repository);
        var query = new GetCurrentTurnQuery(game.Id);

        var result = handler.Handle(query);

        Assert.NotNull(result);
        Assert.Equal(1, result!.PlayerNumber);
        Assert.Equal("Red", result.PlayerColor);
        Assert.Equal("Player 1's Turn (Red)", result.DisplayText);
    }

    [Fact]
    public void Handle_GameNotFound_ReturnsNull()
    {
        var repository = new GameRepository();
        var handler = new GetCurrentTurnQueryHandler(repository);
        var query = new GetCurrentTurnQuery(Guid.NewGuid());

        var result = handler.Handle(query);

        Assert.Null(result);
    }

    [Fact]
    public void Handle_AfterTurnSwitch_ReturnsPlayer2YellowTurn()
    {
        var repository = new GameRepository();
        var game = repository.Create();
        game.PlaceDisc(3);
        repository.Update(game);
        var handler = new GetCurrentTurnQueryHandler(repository);
        var query = new GetCurrentTurnQuery(game.Id);

        var result = handler.Handle(query);

        Assert.NotNull(result);
        Assert.Equal(2, result!.PlayerNumber);
        Assert.Equal("Yellow", result.PlayerColor);
        Assert.Equal("Player 2's Turn (Yellow)", result.DisplayText);
    }
}
