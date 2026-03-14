using Application.DTOs;
using Infrastructure.Persistence;

namespace Application.Features.Game.Commands.PlaceDisc;

public class PlaceDiscCommandHandler
{
    private readonly GameRepository _gameRepository;

    public PlaceDiscCommandHandler(GameRepository gameRepository)
    {
        _gameRepository = gameRepository;
    }

    public PlaceDiscResult Handle(PlaceDiscCommand command)
    {
        var game = _gameRepository.GetById(command.GameId);
        if (game == null)
        {
            return new PlaceDiscResult
            {
                Success = false,
                ErrorMessage = "Game not found"
            };
        }

        if (game.IsColumnFull(command.Column))
        {
            return new PlaceDiscResult
            {
                Success = false,
                ErrorMessage = "Column full, try another",
                CurrentTurn = CreateTurnDto(game)
            };
        }

        var success = game.PlaceDisc(command.Column);
        if (!success)
        {
            return new PlaceDiscResult
            {
                Success = false,
                ErrorMessage = "Invalid move",
                CurrentTurn = CreateTurnDto(game)
            };
        }

        _gameRepository.Update(game);

        return new PlaceDiscResult
        {
            Success = true,
            CurrentTurn = CreateTurnDto(game)
        };
    }

    private TurnDto CreateTurnDto(Domain.Entities.Game game)
    {
        var turn = game.GetCurrentTurn();
        return new TurnDto
        {
            PlayerNumber = turn.PlayerNumber,
            PlayerColor = turn.Color.ToString(),
            DisplayText = turn.GetDisplayText()
        };
    }
}

public class PlaceDiscResult
{
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
    public TurnDto? CurrentTurn { get; set; }
}
