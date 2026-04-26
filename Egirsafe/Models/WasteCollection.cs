namespace Egirsafe.Models;

public class WasteCollection
{
    public string Id { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public DateTime CollectedAt { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string PhotoUrl { get; set; } = string.Empty;
    public string PhotoHash { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public WasteSize EstimatedSize { get; set; }
    public double EstimatedWeight { get; set; }
    public WasteStatus Status { get; set; }
    public int PointsEarned { get; set; }
    public List<string> ModeratorIds { get; set; } = new();
    public DateTime? ApprovedAt { get; set; }
}

public enum WasteSize
{
    Small,
    Medium,
    Large
}

public enum WasteStatus
{
    Pending,
    Approved,
    Rejected
}

public class WasteSubmissionResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string SubmissionId { get; set; } = string.Empty;
}

public class WasteStats
{
    public int PendingCount { get; set; }
    public int ApprovedCount { get; set; }
    public int RejectedCount { get; set; }
    public double TotalWeight { get; set; }
    public int TotalPoints { get; set; }
}
