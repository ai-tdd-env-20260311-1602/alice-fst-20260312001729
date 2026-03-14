using Application.DTOs;
using Application.Features.Game.Commands.PlaceDisc;
using Application.Features.Game.Queries.GetCurrentTurn;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GameController : ControllerBase
{
    private readonly GameRepository _gameRepository;
    private readonly PlaceDiscCommandHandler _placeDiscHandler;
    private readonly GetCurrentTurnQueryHandler _getCurrentTurnHandler;

    public GameController(
        GameRepository gameRepository,
        PlaceDiscCommandHandler placeDiscHandler,
        GetCurrentTurnQueryHandler getCurrentTurnHandler)
    {
        _gameRepository = gameRepository;
        _placeDiscHandler = placeDiscHandler;
        _getCurrentTurnHandler = getCurrentTurnHandler;
    }

    [HttpPost]
    public ActionResult<GameCreatedResponse> CreateGame()
    {
        var game = _gameRepository.Create();
        var turn = game.GetCurrentTurn();
        return Ok(new GameCreatedResponse
        {
            GameId = game.Id,
            CurrentTurn = new TurnDto
            {
                PlayerNumber = turn.PlayerNumber,
                PlayerColor = turn.Color.ToString(),
                DisplayText = turn.GetDisplayText()
            }
        });
    }

    [HttpPost("{gameId}/place-disc")]
    public ActionResult<PlaceDiscResult> PlaceDisc(Guid gameId, [FromBody] PlaceDiscRequest request)
    {
        var command = new PlaceDiscCommand(gameId, request.Column);
        var result = _placeDiscHandler.Handle(command);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    [HttpGet("{gameId}/current-turn")]
    public ActionResult<TurnDto> GetCurrentTurn(Guid gameId)
    {
        var query = new GetCurrentTurnQuery(gameId);
        var result = _getCurrentTurnHandler.Handle(query);

        if (result == null)
        {
            return NotFound("Game not found");
        }

        return Ok(result);
    }
}

public class PlaceDiscRequest
{
    public int Column { get; set; }
}

public class GameCreatedResponse
{
    public Guid GameId { get; set; }
    public TurnDto? CurrentTurn { get; set; }
}
