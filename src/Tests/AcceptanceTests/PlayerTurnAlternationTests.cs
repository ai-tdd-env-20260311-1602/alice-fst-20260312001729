using Domain.Entities;
using Domain.Enums;
using Infrastructure.Persistence;
using Xunit;

namespace AcceptanceTests;

public class PlayerTurnAlternationTests
{
    [Fact]
    public void Scenario1_Player1Red_TakesFirstTurn()
    {
        // Given: A new game has been started
        var game = new Game();

        // When: The game board is displayed
        var turn = game.GetCurrentTurn();

        // Then: The turn indicator displays "Player 1's Turn (Red)" with red color styling
        Assert.Equal(1, turn.PlayerNumber);
        Assert.Equal(PlayerColor.Red, turn.Color);
        Assert.Equal("Player 1's Turn (Red)", turn.GetDisplayText());
    }

    [Fact]
    public void Scenario2_TurnSwitchesToPlayer2_AfterValidPlacement()
    {
        // Given: It is Player 1's turn and column 3 has available space
        var game = new Game();
        Assert.Equal(1, game.CurrentPlayer.Id);
        Assert.False(game.IsColumnFull(3));

        // When: Player 1 clicks on column 3 to place a disc
        var result = game.PlaceDisc(3);

        // Then: A red disc is placed in the lowest available row of column 3
        Assert.True(result);
        Assert.Equal(1, game.Board[5, 3]);

        // AND the turn indicator updates to "Player 2's Turn (Yellow)" with yellow color styling
        var turn = game.GetCurrentTurn();
        Assert.Equal(2, turn.PlayerNumber);
        Assert.Equal(PlayerColor.Yellow, turn.Color);
        Assert.Equal("Player 2's Turn (Yellow)", turn.GetDisplayText());
    }

    [Fact]
    public void Scenario3_TurnSwitchesBackToPlayer1_AfterPlayer2PlacesDisc()
    {
        // Given: It is Player 2's turn and column 5 has available space
        var game = new Game();
        game.PlaceDisc(0);
        Assert.Equal(2, game.CurrentPlayer.Id);
        Assert.False(game.IsColumnFull(5));

        // When: Player 2 clicks on column 5 to place a disc
        var result = game.PlaceDisc(5);

        // Then: A yellow disc is placed in the lowest available row of column 5
        Assert.True(result);
        Assert.Equal(2, game.Board[5, 5]);

        // AND the turn indicator updates to "Player 1's Turn (Red)" with red color styling
        var turn = game.GetCurrentTurn();
        Assert.Equal(1, turn.PlayerNumber);
        Assert.Equal(PlayerColor.Red, turn.Color);
        Assert.Equal("Player 1's Turn (Red)", turn.GetDisplayText());
    }

    [Fact]
    public void Scenario4_TurnDoesNotSwitch_WhenColumnIsFull()
    {
        // Given: It is Player 1's turn and column 2 is completely full with 6 discs
        var game = new Game();
        for (int i = 0; i < 6; i++)
        {
            game.PlaceDisc(2);
        }
        while (game.CurrentPlayer.Id != 1)
        {
            game.PlaceDisc(0);
        }
        Assert.Equal(1, game.CurrentPlayer.Id);
        Assert.True(game.IsColumnFull(2));

        // When: Player 1 clicks on column 2
        var result = game.PlaceDisc(2);

        // Then: No disc is placed
        Assert.False(result);

        // AND the turn indicator remains "Player 1's Turn (Red)"
        var turn = game.GetCurrentTurn();
        Assert.Equal(1, turn.PlayerNumber);
        Assert.Equal(PlayerColor.Red, turn.Color);
        Assert.Equal("Player 1's Turn (Red)", turn.GetDisplayText());
    }

    [Fact]
    public void Scenario5_TurnIndicatorUpdatesImmediately_AfterPlacement()
    {
        // Given: It is Player 1's turn
        var game = new Game();
        Assert.Equal(1, game.CurrentPlayer.Id);

        // When: Player 1 places a disc in any valid column
        game.PlaceDisc(3);

        // Then: The turn indicator updates to "Player 2's Turn (Yellow)" without any perceivable delay
        var turn = game.GetCurrentTurn();
        Assert.Equal(2, turn.PlayerNumber);
        Assert.Equal(PlayerColor.Yellow, turn.Color);
    }

    [Fact]
    public void Scenario6_MultipleTurnAlternations_WorkCorrectly()
    {
        var game = new Game();

        Assert.Equal(1, game.CurrentPlayer.Id);
        Assert.Equal(PlayerColor.Red, game.CurrentPlayer.Color);

        game.PlaceDisc(0);
        Assert.Equal(2, game.CurrentPlayer.Id);
        Assert.Equal(PlayerColor.Yellow, game.CurrentPlayer.Color);

        game.PlaceDisc(1);
        Assert.Equal(1, game.CurrentPlayer.Id);
        Assert.Equal(PlayerColor.Red, game.CurrentPlayer.Color);

        game.PlaceDisc(2);
        Assert.Equal(2, game.CurrentPlayer.Id);
        Assert.Equal(PlayerColor.Yellow, game.CurrentPlayer.Color);

        game.PlaceDisc(3);
        Assert.Equal(1, game.CurrentPlayer.Id);
        Assert.Equal(PlayerColor.Red, game.CurrentPlayer.Color);
    }
}
