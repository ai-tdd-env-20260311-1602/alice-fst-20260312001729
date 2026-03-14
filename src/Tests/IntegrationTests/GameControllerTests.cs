using Application.Features.Game.Commands.PlaceDisc;
using Application.Features.Game.Queries.GetCurrentTurn;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Controllers;
using Xunit;

namespace IntegrationTests;

public class GameControllerTests
{
    private GameController CreateController()
    {
        var repository = new GameRepository();
        var placeDiscHandler = new PlaceDiscCommandHandler(repository);
        var getCurrentTurnHandler = new GetCurrentTurnQueryHandler(repository);
        return new GameController(repository, placeDiscHandler, getCurrentTurnHandler);
    }

    [Fact]
    public void CreateGame_ReturnsGameWithPlayer1RedTurn()
    {
        var controller = CreateController();

        var result = controller.CreateGame();

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<GameCreatedResponse>(okResult.Value);
        Assert.NotEqual(Guid.Empty, response.GameId);
        Assert.NotNull(response.CurrentTurn);
        Assert.Equal(1, response.CurrentTurn!.PlayerNumber);
        Assert.Equal("Red", response.CurrentTurn.PlayerColor);
    }

    [Fact]
    public void PlaceDisc_ValidPlacement_ReturnsUpdatedTurn()
    {
        var controller = CreateController();
        var createResult = controller.CreateGame();
        var okCreateResult = Assert.IsType<OkObjectResult>(createResult.Result);
        var gameResponse = Assert.IsType<GameCreatedResponse>(okCreateResult.Value);

        var placeResult = controller.PlaceDisc(gameResponse.GameId, new PlaceDiscRequest { Column = 3 });

        var okResult = Assert.IsType<OkObjectResult>(placeResult.Result);
        var result = Assert.IsType<PlaceDiscResult>(okResult.Value);
        Assert.True(result.Success);
        Assert.NotNull(result.CurrentTurn);
        Assert.Equal(2, result.CurrentTurn!.PlayerNumber);
        Assert.Equal("Yellow", result.CurrentTurn.PlayerColor);
        Assert.Equal("Player 2's Turn (Yellow)", result.CurrentTurn.DisplayText);
    }

    [Fact]
    public void GetCurrentTurn_ReturnsCorrectDisplayText()
    {
        var controller = CreateController();
        var createResult = controller.CreateGame();
        var okCreateResult = Assert.IsType<OkObjectResult>(createResult.Result);
        var gameResponse = Assert.IsType<GameCreatedResponse>(okCreateResult.Value);

        var turnResult = controller.GetCurrentTurn(gameResponse.GameId);

        var okResult = Assert.IsType<OkObjectResult>(turnResult.Result);
        var turn = Assert.IsType<Application.DTOs.TurnDto>(okResult.Value);
        Assert.Equal("Player 1's Turn (Red)", turn.DisplayText);
    }

    [Fact]
    public void PlaceDisc_FullColumn_ReturnsBadRequest()
    {
        var controller = CreateController();
        var createResult = controller.CreateGame();
        var okCreateResult = Assert.IsType<OkObjectResult>(createResult.Result);
        var gameResponse = Assert.IsType<GameCreatedResponse>(okCreateResult.Value);

        for (int i = 0; i < 6; i++)
        {
            controller.PlaceDisc(gameResponse.GameId, new PlaceDiscRequest { Column = 0 });
        }

        var placeResult = controller.PlaceDisc(gameResponse.GameId, new PlaceDiscRequest { Column = 0 });

        var badRequestResult = Assert.IsType<BadRequestObjectResult>(placeResult.Result);
        var result = Assert.IsType<PlaceDiscResult>(badRequestResult.Value);
        Assert.False(result.Success);
        Assert.Equal("Column full, try another", result.ErrorMessage);
    }

    [Fact]
    public void GetCurrentTurn_GameNotFound_ReturnsNotFound()
    {
        var controller = CreateController();

        var result = controller.GetCurrentTurn(Guid.NewGuid());

        Assert.IsType<NotFoundObjectResult>(result.Result);
    }
}
