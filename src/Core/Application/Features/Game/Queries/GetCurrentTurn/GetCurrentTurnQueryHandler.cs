using Application.DTOs;
using Infrastructure.Persistence;

namespace Application.Features.Game.Queries.GetCurrentTurn;

public class GetCurrentTurnQueryHandler
{
    private readonly GameRepository _gameRepository;

    public GetCurrentTurnQueryHandler(GameRepository gameRepository)
    {
        _gameRepository = gameRepository;
    }

    public TurnDto? Handle(GetCurrentTurnQuery query)
    {
        var game = _gameRepository.GetById(query.GameId);
        if (game == null)
        {
            return null;
        }

        var turn = game.GetCurrentTurn();
        return new TurnDto
        {
            PlayerNumber = turn.PlayerNumber,
            PlayerColor = turn.Color.ToString(),
            DisplayText = turn.GetDisplayText()
        };
    }
}
