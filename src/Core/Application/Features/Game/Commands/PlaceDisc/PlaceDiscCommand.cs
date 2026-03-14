namespace Application.Features.Game.Commands.PlaceDisc;

public class PlaceDiscCommand
{
    public Guid GameId { get; set; }
    public int Column { get; set; }

    public PlaceDiscCommand(Guid gameId, int column)
    {
        GameId = gameId;
        Column = column;
    }
}
