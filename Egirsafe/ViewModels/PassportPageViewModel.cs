using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Egirsafe.Helpers;
using Egirsafe.Models;
using Egirsafe.Services;

namespace Egirsafe.ViewModels;

public partial class PassportPageViewModel : ObservableObject
{
    private readonly IAuthService _authService;
    private readonly ICheckInService _checkInService;
    private readonly IGamificationService _gamificationService;
    private readonly ILocationService _locationService;

    [ObservableProperty] private string userName = "";
    [ObservableProperty] private int totalPoints;
    [ObservableProperty] private int level;
    [ObservableProperty] private string levelName = "";
    [ObservableProperty] private double levelProgress;
    [ObservableProperty] private int pointsToNextLevel;
    [ObservableProperty] private int totalCheckIns;
    [ObservableProperty] private double totalWaste;
    [ObservableProperty] private double totalCarbonSaved;
    [ObservableProperty] private bool isLoading;

    public ObservableCollection<VisitedLocationItem> VisitedLocations { get; } = new();
    public ObservableCollection<BadgeItem> Badges { get; } = new();

    public PassportPageViewModel(
        IAuthService authService,
        ICheckInService checkInService,
        IGamificationService gamificationService,
        ILocationService locationService)
    {
        _authService = authService;
        _checkInService = checkInService;
        _gamificationService = gamificationService;
        _locationService = locationService;
    }

    [RelayCommand]
    public async Task LoadDataAsync()
    {
        IsLoading = true;
        try
        {
            var user = await _authService.GetCurrentUser();
            if (user == null) return;

            UserName = user.Name;
            TotalPoints = user.TotalPoints;
            Level = user.Level;
            LevelName = Constants.Levels[Math.Min(user.Level - 1, Constants.Levels.Length - 1)].Name;
            LevelProgress = await _gamificationService.GetLevelProgress(user.TotalPoints);
            TotalWaste = user.WasteCollected;
            TotalCarbonSaved = user.CarbonFootprintSaved;

            if (Level < Constants.Levels.Length)
                PointsToNextLevel = Constants.Levels[Math.Min(Level, Constants.Levels.Length - 1)].MinPoints - TotalPoints;

            // Visited locations
            var allLocations = await _locationService.GetAllLocations();
            var checkIns = await _checkInService.GetUserCheckIns(user.Id);
            var visitedIds = checkIns.Select(c => c.LocationId).Distinct().ToHashSet();
            TotalCheckIns = checkIns.Count;

            VisitedLocations.Clear();
            foreach (var loc in allLocations)
            {
                VisitedLocations.Add(new VisitedLocationItem
                {
                    Location = loc,
                    IsVisited = visitedIds.Contains(loc.Id),
                    VisitCount = checkIns.Count(c => c.LocationId == loc.Id),
                    LastVisit = checkIns.Where(c => c.LocationId == loc.Id)
                                       .OrderByDescending(c => c.CheckInTime)
                                       .FirstOrDefault()?.CheckInTime
                });
            }

            // Badges
            var allBadges = MockDataService.GetMockBadges();
            Badges.Clear();
            foreach (var badge in allBadges)
            {
                Badges.Add(new BadgeItem
                {
                    Badge = badge,
                    IsEarned = user.BadgeIds.Contains(badge.Id),
                    Progress = user.BadgeIds.Contains(badge.Id) ? badge.RequiredCount : 0
                });
            }
        }
        finally
        {
            IsLoading = false;
        }
    }
}

public class VisitedLocationItem
{
    public GeoLocation Location { get; set; } = new();
    public bool IsVisited { get; set; }
    public int VisitCount { get; set; }
    public DateTime? LastVisit { get; set; }
    public string StatusText => IsVisited ? $"✅ {VisitCount} kez" : "Henuz ziyaret edilmedi";
}

public class BadgeItem
{
    public Badge Badge { get; set; } = new();
    public bool IsEarned { get; set; }
    public int Progress { get; set; }
    public string ProgressText => IsEarned ? "Kazanildi!" : $"{Progress}/{Badge.RequiredCount}";
}
