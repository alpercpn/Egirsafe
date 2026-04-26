namespace Egirsafe.Models;

public class Badge
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string IconUrl { get; set; } = string.Empty;
    public BadgeType Type { get; set; }
    public int RequiredCount { get; set; }
}

public enum BadgeType
{
    VisitLakes,
    CollectWaste,
    LocalPurchase,
    TotalPoints,
    CarbonNeutral,
    Special
}
