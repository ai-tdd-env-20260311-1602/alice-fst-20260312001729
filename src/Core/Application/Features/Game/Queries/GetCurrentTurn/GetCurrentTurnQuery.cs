namespace Application.Features.Game.Queries.GetCurrentTurn;

public class GetCurrentTurnQuery
{
    public Guid GameId { get; set; }

    public GetCurrentTurnQuery(Guid gameId)
    {
        GameId = gameId;
    }
}
