using Egirsafe.Helpers;
using Egirsafe.Models;
using GeoLocation = Egirsafe.Models.GeoLocation;

namespace Egirsafe.Services;

public class CheckInService : ICheckInService
{
    private readonly ILocationService _locationService;
    private readonly IGamificationService _gamificationService;
    private readonly List<CheckIn> _checkIns = new();

    public CheckInService(ILocationService locationService, IGamificationService gamificationService)
    {
        _locationService = locationService;
        _gamificationService = gamificationService;
    }

    public async Task<CheckInResult> ValidateAndCheckIn(string userId, string locationId, double latitude, double longitude)
    {
        var location = await _locationService.GetLocationById(locationId);
        if (location == null)
            return new CheckInResult { Success = false, Message = "Lokasyon bulunamadi." };

        double distance = DistanceCalculator.CalculateDistance(latitude, longitude, location.Latitude, location.Longitude);

        if (distance > Constants.CheckInRadiusMeters)
            return new CheckInResult
            {
                Success = false,
                Message = $"Cok uzaktasin! ({distance:F0}m) 100m icine yaklas.",
                Distance = distance
            };

        if (await HasCheckedInToday(userId, locationId))
            return new CheckInResult { Success = false, Message = "Bugun burada zaten check-in yaptin!" };

        int dailyCount = await GetDailyCheckInCount(userId);
        if (dailyCount >= Constants.MaxDailyCheckIns)
            return new CheckInResult { Success = false, Message = "Gunluk check-in limitine ulastin! (max 10)" };

        int points = await _gamificationService.CalculatePoints(locationId, location.BasePoints);
        bool bonusApplied = location.CurrentCrowdLevel < Constants.LowCrowdThreshold;

        var checkIn = new CheckIn
        {
            Id = Guid.NewGuid().ToString(),
            UserId = userId,
            LocationId = locationId,
            CheckInTime = DateTime.Now,
            UserLatitude = latitude,
            UserLongitude = longitude,
            PointsEarned = points,
            BonusApplied = bonusApplied,
            DistanceFromLocation = distance
        };
        _checkIns.Add(checkIn);

        await _gamificationService.UpdateUserPoints(userId, points);
        var newBadges = await _gamificationService.CheckNewBadges(userId);

        int currentPoints = MockDataService.GetMockUser().TotalPoints + points;
        int newLevel = await _gamificationService.CalculateLevel(currentPoints);
        bool leveledUp = newLevel > MockDataService.GetMockUser().Level;

        return new CheckInResult
        {
            Success = true,
            Message = bonusApplied
                ? $"Check-in basarili! +{points} puan (BONUS!)"
                : $"Check-in basarili! +{points} puan",
            PointsEarned = points,
            BonusApplied = bonusApplied,
            NewBadges = newBadges,
            LeveledUp = leveledUp,
            NewLevel = newLevel,
            Distance = distance
        };
    }

    public Task<List<CheckIn>> GetUserCheckIns(string userId)
        => Task.FromResult(_checkIns.Where(c => c.UserId == userId).OrderByDescending(c => c.CheckInTime).ToList());

    public Task<bool> HasCheckedInToday(string userId, string locationId)
    {
        bool result = _checkIns.Any(c =>
            c.UserId == userId &&
            c.LocationId == locationId &&
            c.CheckInTime.Date == DateTime.Today);
        return Task.FromResult(result);
    }

    public Task<int> GetDailyCheckInCount(string userId)
    {
        int count = _checkIns.Count(c => c.UserId == userId && c.CheckInTime.Date == DateTime.Today);
        return Task.FromResult(count);
    }
}
