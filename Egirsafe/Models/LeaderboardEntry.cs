namespace Egirsafe.Models;

public class LeaderboardEntry
{
    public int Rank { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public int Points { get; set; }
    public bool IsCurrentUser { get; set; }

    public string RankDisplay => Rank switch
    {
        1 => "🥇",
        2 => "🥈",
        3 => "🥉",
        _ => Rank.ToString()
    };
}
