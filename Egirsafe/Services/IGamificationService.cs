using Egirsafe.Models;

namespace Egirsafe.Services;

public interface IGamificationService
{
    Task<int> CalculatePoints(string locationId, int basePoints);
    Task UpdateUserPoints(string userId, int points);
    Task<List<Badge>> CheckNewBadges(string userId);
    Task<int> CalculateLevel(int totalPoints);
    Task<double> GetLevelProgress(int currentPoints);
    Task<List<DailyQuest>> GetDailyQuests(string userId);
    Task CompleteQuest(string userId, string questId);
    Task<List<LeaderboardEntry>> GetWeeklyLeaderboard(int topCount = 10);
}
