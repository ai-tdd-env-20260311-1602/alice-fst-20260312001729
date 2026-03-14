using Domain.Entities;

namespace Infrastructure.Persistence;

public class GameRepository
{
    private readonly Dictionary<Guid, Game> _games = new();

    public Game Create()
    {
        var game = new Game();
        _games[game.Id] = game;
        return game;
    }

    public Game? GetById(Guid id)
    {
        return _games.TryGetValue(id, out var game) ? game : null;
    }

    public void Update(Game game)
    {
        _games[game.Id] = game;
    }

    public void Delete(Guid id)
    {
        _games.Remove(id);
    }
}
