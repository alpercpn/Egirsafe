using Egirsafe.Helpers;
using Egirsafe.Models;

namespace Egirsafe.Services;

public class GamificationService : IGamificationService
{
    private readonly ILocationService _locationService;
    private readonly List<DailyQuest> _quests;

    public GamificationService(ILocationService locationService)
    {
        _locationService = locationService;
        _quests = MockDataService.GetMockDailyQuests("user1");
    }

    public async Task<int> CalculatePoints(string locationId, int basePoints)
    {
        int crowdLevel = await _locationService.GetCrowdLevel(locationId);

        double multiplier = crowdLevel switch
        {
            < 40 => Constants.LowCrowdMultiplier,
            < 60 => Constants.MediumCrowdMultiplier,
            _ => Constants.NormalCrowdMultiplier
        };

        return (int)(basePoints * multiplier);
    }

    public Task UpdateUserPoints(string userId, int points)
    {
        // In a real app, this would persist to database
        return Task.CompletedTask;
    }

    public Task<List<Badge>> CheckNewBadges(string userId)
    {
        // Simplified badge checking
        return Task.FromResult(new List<Badge>());
    }

    public Task<int> CalculateLevel(int totalPoints)
    {
        int level = 1;
        for (int i = Constants.Levels.Length - 1; i >= 0; i--)
        {
            if (totalPoints >= Constants.Levels[i].MinPoints)
            {
                level = i + 1;
                break;
            }
        }
        return Task.FromResult(level);
    }

    public Task<double> GetLevelProgress(int currentPoints)
    {
        int currentLevelIndex = 0;
        for (int i = Constants.Levels.Length - 1; i >= 0; i--)
        {
            if (currentPoints >= Constants.Levels[i].MinPoints)
            {
                currentLevelIndex = i;
                break;
            }
        }

        if (currentLevelIndex >= Constants.Levels.Length - 1)
            return Task.FromResult(1.0);

        int currentMin = Constants.Levels[currentLevelIndex].MinPoints;
        int nextMin = Constants.Levels[currentLevelIndex + 1].MinPoints;
        double progress = (double)(currentPoints - currentMin) / (nextMin - currentMin);
        return Task.FromResult(Math.Clamp(progress, 0, 1));
    }

    public Task<List<DailyQuest>> GetDailyQuests(string userId)
        => Task.FromResult(_quests.ToList());

    public Task CompleteQuest(string userId, string questId)
    {
        var quest = _quests.FirstOrDefault(q => q.Id == questId);
        if (quest != null)
        {
            quest.IsCompleted = true;
            quest.CompletedAt = DateTime.Now;
        }
        return Task.CompletedTask;
    }

    public Task<List<LeaderboardEntry>> GetWeeklyLeaderboard(int topCount = 10)
        => Task.FromResult(MockDataService.GetMockLeaderboard());
}
