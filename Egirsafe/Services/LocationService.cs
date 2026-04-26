using Egirsafe.Helpers;
using Egirsafe.Models;

namespace Egirsafe.Services;

public class LocationService : ILocationService
{
    private readonly List<GeoLocation> _locations;

    public LocationService()
    {
        _locations = MockDataService.GetMockLocations();
    }

    public Task<List<GeoLocation>> GetAllLocations()
        => Task.FromResult(_locations.Where(l => l.IsActive).ToList());

    public Task<List<GeoLocation>> GetNearbyLocations(double latitude, double longitude, double radiusKm)
    {
        var nearby = _locations
            .Where(l => l.IsActive)
            .Select(l => new
            {
                Location = l,
                Distance = DistanceCalculator.CalculateDistanceKm(latitude, longitude, l.Latitude, l.Longitude)
            })
            .Where(x => x.Distance <= radiusKm)
            .OrderBy(x => x.Distance)
            .Select(x => x.Location)
            .ToList();

        return Task.FromResult(nearby);
    }

    public Task<List<GeoLocation>> GetRecommendedLocations(string userId)
    {
        var recommended = _locations
            .Where(l => l.IsActive)
            .OrderBy(l => l.CurrentCrowdLevel)
            .ThenByDescending(l => l.Rating)
            .Take(3)
            .ToList();

        return Task.FromResult(recommended);
    }

    public Task<GeoLocation?> GetLocationById(string locationId)
        => Task.FromResult(_locations.FirstOrDefault(l => l.Id == locationId));

    public Task<int> GetCrowdLevel(string locationId)
    {
        var loc = _locations.FirstOrDefault(l => l.Id == locationId);
        return Task.FromResult(loc?.CurrentCrowdLevel ?? 0);
    }
}
