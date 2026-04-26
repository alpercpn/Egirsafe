using Egirsafe.Models;

namespace Egirsafe.Services;

public interface ILocationService
{
    Task<List<GeoLocation>> GetAllLocations();
    Task<List<GeoLocation>> GetNearbyLocations(double latitude, double longitude, double radiusKm);
    Task<List<GeoLocation>> GetRecommendedLocations(string userId);
    Task<GeoLocation?> GetLocationById(string locationId);
    Task<int> GetCrowdLevel(string locationId);
}
