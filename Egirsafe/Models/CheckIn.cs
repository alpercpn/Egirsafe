namespace Egirsafe.Models;

public class CheckIn
{
    public string Id { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string LocationId { get; set; } = string.Empty;
    public DateTime CheckInTime { get; set; }
    public double UserLatitude { get; set; }
    public double UserLongitude { get; set; }
    public int PointsEarned { get; set; }
    public bool BonusApplied { get; set; }
    public double DistanceFromLocation { get; set; }
}

public class CheckInResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public int PointsEarned { get; set; }
    public bool BonusApplied { get; set; }
    public List<Badge> NewBadges { get; set; } = new();
    public bool LeveledUp { get; set; }
    public int NewLevel { get; set; }
    public double Distance { get; set; }
}
