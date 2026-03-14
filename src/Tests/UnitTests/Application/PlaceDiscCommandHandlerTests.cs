using Application.Features.Game.Commands.PlaceDisc;
using Domain.Entities;
using Infrastructure.Persistence;
using Xunit;

namespace UnitTests.Application;

public class PlaceDiscCommandHandlerTests
{
    [Fact]
    public void Handle_ValidPlacement_SwitchesTurn()
    {
        var repository = new GameRepository();
        var game = repository.Create();
        var handler = new PlaceDiscCommandHandler(repository);
        var command = new PlaceDiscCommand(game.Id, 3);

        var result = handler.Handle(command);

        Assert.True(result.Success);
        Assert.NotNull(result.CurrentTurn);
        Assert.Equal(2, result.CurrentTurn!.PlayerNumber);
        Assert.Equal("Yellow", result.CurrentTurn.PlayerColor);
    }

    [Fact]
    public void Handle_InvalidColumn_DoesNotSwitchTurn()
    {
        var repository = new GameRepository();
        var game = repository.Create();
        var handler = new PlaceDiscCommandHandler(repository);
        var command = new PlaceDiscCommand(game.Id, -1);

        var result = handler.Handle(command);

        Assert.False(result.Success);
        Assert.NotNull(result.CurrentTurn);
        Assert.Equal(1, result.CurrentTurn!.PlayerNumber);
    }

    [Fact]
    public void Handle_FullColumn_DoesNotSwitchTurn_ReturnsColumnFullError()
    {
        var repository = new GameRepository();
        var game = repository.Create();
        for (int i = 0; i < 6; i++)
        {
            game.PlaceDisc(0);
        }
        repository.Update(game);
        var currentPlayerId = game.CurrentPlayer.Id;
        var handler = new PlaceDiscCommandHandler(repository);
        var command = new PlaceDiscCommand(game.Id, 0);

        var result = handler.Handle(command);

        Assert.False(result.Success);
        Assert.Equal("Column full, try another", result.ErrorMessage);
        Assert.NotNull(result.CurrentTurn);
        Assert.Equal(currentPlayerId, result.CurrentTurn!.PlayerNumber);
    }

    [Fact]
    public void Handle_GameNotFound_ReturnsError()
    {
        var repository = new GameRepository();
        var handler = new PlaceDiscCommandHandler(repository);
        var command = new PlaceDiscCommand(Guid.NewGuid(), 3);

        var result = handler.Handle(command);

        Assert.False(result.Success);
        Assert.Equal("Game not found", result.ErrorMessage);
    }

    [Fact]
    public void Handle_MultiplePlacements_AlternatesTurns()
    {
        var repository = new GameRepository();
        var game = repository.Create();
        var handler = new PlaceDiscCommandHandler(repository);

        var result1 = handler.Handle(new PlaceDiscCommand(game.Id, 0));
        Assert.True(result1.Success);
        Assert.Equal(2, result1.CurrentTurn!.PlayerNumber);

        var result2 = handler.Handle(new PlaceDiscCommand(game.Id, 1));
        Assert.True(result2.Success);
        Assert.Equal(1, result2.CurrentTurn!.PlayerNumber);

        var result3 = handler.Handle(new PlaceDiscCommand(game.Id, 2));
        Assert.True(result3.Success);
        Assert.Equal(2, result3.CurrentTurn!.PlayerNumber);
    }
}
