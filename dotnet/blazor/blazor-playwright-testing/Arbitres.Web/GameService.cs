namespace Arbitres.Web;

// Les matchs sont gardés en mémoire pour que l'exemple fonctionne sans base de données.
public class GameService
{
    private readonly Lock _lock = new();
    private readonly List<Game> _games =
    [
        new(1, "Expos", "Blue Jays", DateTime.Today.AddDays(1).AddHours(19), 2, ["Alex", "Sam"]),
        new(2, "Capitales", "Aigles", DateTime.Today.AddDays(2).AddHours(13), 2, ["Alex"]),
        new(3, "Expos", "Capitales", DateTime.Today.AddDays(3).AddHours(19), 3, []),
    ];

    public Task<Game[]> GetUpcomingGamesAsync()
    {
        lock (_lock)
        {
            return Task.FromResult(_games.ToArray());
        }
    }

    public Task VolunteerAsync(int gameId, string umpire)
    {
        lock (_lock)
        {
            var index = _games.FindIndex(g => g.Id == gameId);
            var game = _games[index];
            if (game.MissingUmpires > 0 && !game.Umpires.Contains(umpire))
            {
                _games[index] = game with { Umpires = [.. game.Umpires, umpire] };
            }
        }

        return Task.CompletedTask;
    }
}
