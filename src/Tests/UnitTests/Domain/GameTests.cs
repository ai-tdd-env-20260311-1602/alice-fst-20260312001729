using Domain.Entities;
using Domain.Enums;
using Xunit;

namespace UnitTests.Domain;

public class GameTests
{
    [Fact]
    public void NewGame_Player1Red_IsFirstPlayer()
    {
        var game = new Game();

        Assert.Equal(1, game.CurrentPlayer.Id);
        Assert.Equal(PlayerColor.Red, game.CurrentPlayer.Color);
    }

    [Fact]
    public void SwitchTurn_FromPlayer1_SwitchesToPlayer2()
    {
        var game = new Game();

        game.SwitchTurn();

        Assert.Equal(2, game.CurrentPlayer.Id);
        Assert.Equal(PlayerColor.Yellow, game.CurrentPlayer.Color);
    }

    [Fact]
    public void SwitchTurn_FromPlayer2_SwitchesBackToPlayer1()
    {
        var game = new Game();
        game.SwitchTurn();

        game.SwitchTurn();

        Assert.Equal(1, game.CurrentPlayer.Id);
        Assert.Equal(PlayerColor.Red, game.CurrentPlayer.Color);
    }

    [Fact]
    public void PlaceDisc_ValidColumn_SwitchesTurn()
    {
        var game = new Game();
        Assert.Equal(1, game.CurrentPlayer.Id);

        var result = game.PlaceDisc(3);

        Assert.True(result);
        Assert.Equal(2, game.CurrentPlayer.Id);
    }

    [Fact]
    public void PlaceDisc_InvalidColumn_DoesNotSwitchTurn()
    {
        var game = new Game();
        Assert.Equal(1, game.CurrentPlayer.Id);

        var result = game.PlaceDisc(-1);

        Assert.False(result);
        Assert.Equal(1, game.CurrentPlayer.Id);
    }

    [Fact]
    public void PlaceDisc_FullColumn_DoesNotSwitchTurn()
    {
        var game = new Game();
        for (int i = 0; i < 6; i++)
        {
            game.PlaceDisc(0);
        }
        var currentPlayerId = game.CurrentPlayer.Id;

        var result = game.PlaceDisc(0);

        Assert.False(result);
        Assert.Equal(currentPlayerId, game.CurrentPlayer.Id);
    }

    [Fact]
    public void GetCurrentTurn_NewGame_ReturnsPlayer1RedTurn()
    {
        var game = new Game();

        var turn = game.GetCurrentTurn();

        Assert.Equal(1, turn.PlayerNumber);
        Assert.Equal(PlayerColor.Red, turn.Color);
        Assert.Equal("Player 1's Turn (Red)", turn.GetDisplayText());
    }

    [Fact]
    public void GetCurrentTurn_AfterSwitch_ReturnsPlayer2YellowTurn()
    {
        var game = new Game();
        game.SwitchTurn();

        var turn = game.GetCurrentTurn();

        Assert.Equal(2, turn.PlayerNumber);
        Assert.Equal(PlayerColor.Yellow, turn.Color);
        Assert.Equal("Player 2's Turn (Yellow)", turn.GetDisplayText());
    }

    [Fact]
    public void IsColumnFull_EmptyColumn_ReturnsFalse()
    {
        var game = new Game();

        Assert.False(game.IsColumnFull(0));
    }

    [Fact]
    public void IsColumnFull_FullColumn_ReturnsTrue()
    {
        var game = new Game();
        for (int i = 0; i < 6; i++)
        {
            game.PlaceDisc(0);
        }

        Assert.True(game.IsColumnFull(0));
    }
}
