using Egirsafe.Models;

namespace Egirsafe.Services;

public interface ICheckInService
{
    Task<CheckInResult> ValidateAndCheckIn(string userId, string locationId, double latitude, double longitude);
    Task<List<CheckIn>> GetUserCheckIns(string userId);
    Task<bool> HasCheckedInToday(string userId, string locationId);
    Task<int> GetDailyCheckInCount(string userId);
}
