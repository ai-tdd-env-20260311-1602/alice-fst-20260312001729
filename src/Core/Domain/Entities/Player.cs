using Domain.Enums;

namespace Domain.Entities;

public class Player
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public PlayerColor Color { get; private set; }

    public Player(int id, string name, PlayerColor color)
    {
        Id = id;
        Name = name;
        Color = color;
    }
}
