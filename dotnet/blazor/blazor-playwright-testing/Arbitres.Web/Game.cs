namespace Arbitres.Web;

public record Game(int Id, string HomeTeam, string AwayTeam, DateTime StartTime, int RequiredUmpires, string[] Umpires)
{
    public int MissingUmpires => RequiredUmpires - Umpires.Length;
}
