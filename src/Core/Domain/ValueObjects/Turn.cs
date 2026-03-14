using Domain.Enums;

namespace Domain.ValueObjects;

public class Turn
{
    public int PlayerNumber { get; }
    public PlayerColor Color { get; }

    public Turn(int playerNumber, PlayerColor color)
    {
        PlayerNumber = playerNumber;
        Color = color;
    }

    public string GetDisplayText()
    {
        return $"Player {PlayerNumber}'s Turn ({Color})";
    }
}
