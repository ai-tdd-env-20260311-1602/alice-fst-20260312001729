using Domain.Enums;
using Domain.ValueObjects;

namespace Domain.Entities;

public class Game
{
    public Guid Id { get; private set; }
    public Player CurrentPlayer { get; private set; }
    public List<Player> Players { get; private set; }
    public int[,] Board { get; private set; }

    private const int Rows = 6;
    private const int Columns = 7;

    public Game()
    {
        Id = Guid.NewGuid();
        Board = new int[Rows, Columns];
        Players = new List<Player>
        {
            new Player(1, "Player 1", PlayerColor.Red),
            new Player(2, "Player 2", PlayerColor.Yellow)
        };
        CurrentPlayer = Players[0];
    }

    public Game(Guid id) : this()
    {
        Id = id;
    }

    public Turn GetCurrentTurn()
    {
        return new Turn(CurrentPlayer.Id, CurrentPlayer.Color);
    }

    public bool PlaceDisc(int column)
    {
        if (column < 0 || column >= Columns)
        {
            return false;
        }

        for (int row = Rows - 1; row >= 0; row--)
        {
            if (Board[row, column] == 0)
            {
                Board[row, column] = CurrentPlayer.Id;
                SwitchTurn();
                return true;
            }
        }

        return false;
    }

    public bool IsColumnFull(int column)
    {
        if (column < 0 || column >= Columns)
        {
            return true;
        }
        return Board[0, column] != 0;
    }

    public void SwitchTurn()
    {
        CurrentPlayer = CurrentPlayer.Id == 1 ? Players[1] : Players[0];
    }
}
