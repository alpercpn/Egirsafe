namespace Egirsafe.Models;

public class Event
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public EventType Type { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public int ParticipantCount { get; set; }
    public int MaxParticipants { get; set; }
    public int PointsReward { get; set; }
    public double TotalWasteCollected { get; set; }
    public List<string> ParticipantIds { get; set; } = new();
    public string OrganizerName { get; set; } = string.Empty;
}

public enum EventType
{
    WasteCollection,
    TreePlanting,
    Education
}
