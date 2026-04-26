namespace Egirsafe.Models;

public class GeoLocation
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public int BasePoints { get; set; }
    public int CurrentCrowdLevel { get; set; }
    public string Category { get; set; } = string.Empty;
    public double Rating { get; set; }
    public bool IsActive { get; set; } = true;
}
