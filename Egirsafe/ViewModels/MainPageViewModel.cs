using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Egirsafe.Helpers;
using Egirsafe.Models;
using Egirsafe.Services;

namespace Egirsafe.ViewModels;

public partial class MainPageViewModel : ObservableObject
{
    private readonly IAuthService _authService;
    private readonly ILocationService _locationService;
    private readonly ICheckInService _checkInService;
    private readonly IGamificationService _gamificationService;

    [ObservableProperty] private string userName = "";
    [ObservableProperty] private string greeting = "Merhaba!";
    [ObservableProperty] private int totalPoints;
    [ObservableProperty] private int level;
    [ObservableProperty] private string levelName = "";
    [ObservableProperty] private double levelProgress;
    [ObservableProperty] private int pointsToNextLevel;
    [ObservableProperty] private int badgeCount;
    [ObservableProperty] private bool isLoading;

    // Tohum ekonomisi
    [ObservableProperty] private int seeds;
    [ObservableProperty] private int crackedSeeds;
    [ObservableProperty] private int saplings;
    [ObservableProperty] private int trees;
    [ObservableProperty] private int wheelSpins;
    [ObservableProperty] private bool hasWheelSpins;

    [ObservableProperty] private double carbonSaved;
    [ObservableProperty] private double wasteCollected;
    [ObservableProperty] private int dailyQuestProgress;
    [ObservableProperty] private int dailyQuestTotal;
    [ObservableProperty] private string dailyQuestSummary = "";

    // Simulated user location (Egirdir area)
    [ObservableProperty] private double userLatitude = 38.0530;
    [ObservableProperty] private double userLongitude = 30.8560;

    public ObservableCollection<LocationItem> NearbyLocations { get; } = new();
    public ObservableCollection<LocationItem> Recommendations { get; } = new();
    public ObservableCollection<DailyQuestItem> DailyQuests { get; } = new();
    public ObservableCollection<LeaderboardEntry> Leaderboard { get; } = new();

    public MainPageViewModel(
        IAuthService authService,
        ILocationService locationService,
        ICheckInService checkInService,
        IGamificationService gamificationService)
    {
        _authService = authService;
        _locationService = locationService;
        _checkInService = checkInService;
        _gamificationService = gamificationService;
    }

    [RelayCommand]
    public async Task LoadDataAsync()
    {
        IsLoading = true;
        try
        {
            var user = await _authService.GetCurrentUser();
            if (user == null) return;

            UserName = user.Name.Split(' ').FirstOrDefault() ?? user.Name;
            Greeting = GetGreeting();
            TotalPoints = user.TotalPoints;
            Level = user.Level;
            LevelName = Constants.Levels[Math.Min(user.Level - 1, Constants.Levels.Length - 1)].Name;
            LevelProgress = await _gamificationService.GetLevelProgress(user.TotalPoints);
            BadgeCount = user.BadgeIds.Count;
            CarbonSaved = user.CarbonFootprintSaved;
            WasteCollected = user.WasteCollected;

            Seeds = user.Seeds;
            CrackedSeeds = user.CrackedSeeds;
            Saplings = user.Saplings;
            Trees = user.Trees;
            WheelSpins = user.WheelSpins;
            HasWheelSpins = WheelSpins > 0;

            if (Level < Constants.Levels.Length)
                PointsToNextLevel = Math.Max(0,
                    Constants.Levels[Math.Min(Level, Constants.Levels.Length - 1)].MinPoints - TotalPoints);

            // Nearby locations
            var allLocations = await _locationService.GetAllLocations();
            NearbyLocations.Clear();
            foreach (var loc in allLocations.Take(3))
            {
                double dist = DistanceCalculator.CalculateDistanceKm(UserLatitude, UserLongitude, loc.Latitude, loc.Longitude);
                int pts = await _gamificationService.CalculatePoints(loc.Id, loc.BasePoints);
                bool canCheckIn = dist * 1000 <= Constants.CheckInRadiusMeters;
                NearbyLocations.Add(new LocationItem
                {
                    Location = loc,
                    DistanceKm = dist,
                    CalculatedPoints = pts,
                    CanCheckIn = canCheckIn,
                    CheckInCommand = CheckInCommand
                });
            }

            // Recommendations
            var recs = await _locationService.GetRecommendedLocations(user.Id);
            Recommendations.Clear();
            foreach (var loc in recs)
            {
                double dist = DistanceCalculator.CalculateDistanceKm(UserLatitude, UserLongitude, loc.Latitude, loc.Longitude);
                int pts = await _gamificationService.CalculatePoints(loc.Id, loc.BasePoints);
                Recommendations.Add(new LocationItem
                {
                    Location = loc,
                    DistanceKm = dist,
                    CalculatedPoints = pts,
                    CheckInCommand = CheckInCommand
                });
            }

            // Daily quests
            var quests = await _gamificationService.GetDailyQuests(user.Id);
            DailyQuests.Clear();
            foreach (var q in quests)
                DailyQuests.Add(new DailyQuestItem(q));
            DailyQuestTotal = quests.Count;
            DailyQuestProgress = quests.Count(q => q.IsCompleted);
            DailyQuestSummary = $"{DailyQuestProgress}/{DailyQuestTotal} tamamlandi";

            // Leaderboard
            var lb = await _gamificationService.GetWeeklyLeaderboard();
            Leaderboard.Clear();
            foreach (var entry in lb.Take(5))
                Leaderboard.Add(entry);
        }
        finally
        {
            IsLoading = false;
        }
    }

    private static string GetGreeting()
    {
        var hour = DateTime.Now.Hour;
        return hour switch
        {
            < 6 => "Iyi geceler",
            < 12 => "Gunaydin",
            < 18 => "Merhaba",
            _ => "Iyi aksamlar"
        };
    }

    [RelayCommand]
    public async Task OpenGardenAsync()
    {
        var services = Application.Current?.Handler?.MauiContext?.Services;
        var page = services?.GetService(typeof(Egirsafe.Views.GamePage)) as Page;
        var nav = Application.Current?.Windows[0].Page?.Navigation;
        if (page is not null && nav is not null)
            await nav.PushModalAsync(page);
    }

    [RelayCommand]
    public async Task OpenWheelAsync()
    {
        var services = Application.Current?.Handler?.MauiContext?.Services;
        var page = services?.GetService(typeof(Egirsafe.Views.WheelPage)) as Page;
        var nav = Application.Current?.Windows[0].Page?.Navigation;
        if (page is not null && nav is not null)
            await nav.PushModalAsync(page);
    }

    [RelayCommand]
    public async Task CheckInAsync(string locationId)
    {
        var result = await _checkInService.ValidateAndCheckIn("user1", locationId, UserLatitude, UserLongitude);
        if (result.Success)
        {
            TotalPoints += result.PointsEarned;
            await DialogHelper.DisplayAlert("Basarili!", result.Message, "Tamam");
            await LoadDataAsync();
        }
        else
        {
            await DialogHelper.DisplayAlert("Bilgi", result.Message, "Tamam");
        }
    }
}

public partial class DailyQuestItem : ObservableObject
{
    public DailyQuest Quest { get; }
    public DailyQuestItem(DailyQuest quest) { Quest = quest; }

    public string Title => Quest.Title;
    public string CategoryIcon => QuestCategoryInfo.Icon(Quest.Category);
    public string CategoryName => QuestCategoryInfo.Name(Quest.Category);
    public Color CategoryColor => QuestCategoryInfo.Color(Quest.Category);
    public int Points => Quest.Points;
    public int SeedReward => Quest.SeedReward;
    public bool IsCompleted => Quest.IsCompleted;
    public double Progress => Quest.Progress;
    public string ProgressText => Quest.ProgressText;
    public string StatusGlyph => Quest.IsCompleted ? "✓" : "▸";
}

public class LocationItem
{
    public GeoLocation Location { get; set; } = new();
    public double DistanceKm { get; set; }
    public int CalculatedPoints { get; set; }
    public bool CanCheckIn { get; set; }
    public ICommand? CheckInCommand { get; set; }

    public string DistanceText => DistanceKm < 1
        ? $"{DistanceKm * 1000:F0}m"
        : $"{DistanceKm:F1} km";

    public string CrowdText => Location.CurrentCrowdLevel switch
    {
        < 40 => "Az yogun",
        < 60 => "Orta yogun",
        _ => "Kalabalik"
    };

    public string CrowdIcon => Location.CurrentCrowdLevel switch
    {
        < 40 => "🟢",
        < 60 => "🟡",
        _ => "🔴"
    };
}
