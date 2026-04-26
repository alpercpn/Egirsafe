using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Egirsafe.Helpers;
using Egirsafe.Models;
using Egirsafe.Services;

namespace Egirsafe.ViewModels;

public partial class MapPageViewModel : ObservableObject
{
    private readonly ILocationService _locationService;
    private readonly ICheckInService _checkInService;
    private readonly IGamificationService _gamificationService;

    [ObservableProperty] private bool isLoading;
    [ObservableProperty] private LocationItem? selectedLocation;
    [ObservableProperty] private bool showOnlyUnvisited;
    [ObservableProperty] private bool showOnlyLowCrowd;
    [ObservableProperty] private double userLatitude = 38.0530;
    [ObservableProperty] private double userLongitude = 30.8560;

    partial void OnShowOnlyLowCrowdChanged(bool value) => _ = LoadLocationsAsync();

    public ObservableCollection<LocationItem> Locations { get; } = new();

    public MapPageViewModel(
        ILocationService locationService,
        ICheckInService checkInService,
        IGamificationService gamificationService)
    {
        _locationService = locationService;
        _checkInService = checkInService;
        _gamificationService = gamificationService;
    }

    [RelayCommand]
    public async Task LoadLocationsAsync()
    {
        IsLoading = true;
        try
        {
            var allLocations = await _locationService.GetAllLocations();
            Locations.Clear();

            foreach (var loc in allLocations)
            {
                if (ShowOnlyLowCrowd && loc.CurrentCrowdLevel >= 50)
                    continue;

                double dist = DistanceCalculator.CalculateDistanceKm(UserLatitude, UserLongitude, loc.Latitude, loc.Longitude);
                int pts = await _gamificationService.CalculatePoints(loc.Id, loc.BasePoints);
                bool canCheckIn = dist * 1000 <= Constants.CheckInRadiusMeters;

                Locations.Add(new LocationItem
                {
                    Location = loc,
                    DistanceKm = dist,
                    CalculatedPoints = pts,
                    CanCheckIn = canCheckIn,
                    CheckInCommand = CheckInCommand
                });
            }
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    public void ToggleAll()
    {
        ShowOnlyLowCrowd = false;
    }

    [RelayCommand]
    public void ToggleLowCrowd()
    {
        ShowOnlyLowCrowd = !ShowOnlyLowCrowd;
    }

    [RelayCommand]
    public async Task CheckInAsync(string locationId)
    {
        var result = await _checkInService.ValidateAndCheckIn("user1", locationId, UserLatitude, UserLongitude);
        if (result.Success)
        {
            await DialogHelper.DisplayAlert("Basarili!", result.Message, "Tamam");
            await LoadLocationsAsync();
        }
        else
        {
            await DialogHelper.DisplayAlert("Bilgi", result.Message, "Tamam");
        }
    }
}
