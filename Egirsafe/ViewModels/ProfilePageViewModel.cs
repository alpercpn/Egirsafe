using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Egirsafe.Helpers;
using Egirsafe.Services;

namespace Egirsafe.ViewModels;

public partial class ProfilePageViewModel : ObservableObject
{
    private readonly IAuthService _authService;

    [ObservableProperty] private string userName = "";
    [ObservableProperty] private string email = "";
    [ObservableProperty] private int totalPoints;
    [ObservableProperty] private int level;
    [ObservableProperty] private string levelName = "";
    [ObservableProperty] private double carbonSaved;
    [ObservableProperty] private double wasteCollected;
    [ObservableProperty] private bool isLoading;

    // Tohum ekonomisi
    [ObservableProperty] private int seeds;
    [ObservableProperty] private int crackedSeeds;
    [ObservableProperty] private int saplings;
    [ObservableProperty] private int trees;
    [ObservableProperty] private int wheelSpins;
    [ObservableProperty] private int treesPlanted;
    [ObservableProperty] private int animalsHelped;

    public ProfilePageViewModel(IAuthService authService)
    {
        _authService = authService;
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
            Email = user.Email;
            TotalPoints = user.TotalPoints;
            Level = user.Level;
            LevelName = Constants.Levels[Math.Min(user.Level - 1, Constants.Levels.Length - 1)].Name;
            CarbonSaved = user.CarbonFootprintSaved;
            WasteCollected = user.WasteCollected;
            Seeds = user.Seeds;
            CrackedSeeds = user.CrackedSeeds;
            Saplings = user.Saplings;
            Trees = user.Trees;
            WheelSpins = user.WheelSpins;
            TreesPlanted = user.TreesPlanted;
            AnimalsHelped = user.AnimalsHelped;
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    public Task OpenSettingsAsync()
        => DialogHelper.DisplayAlert("Ayarlar", "Ayarlar sayfasi yakinda eklenecek.", "Tamam");

    [RelayCommand]
    public Task OpenStatsAsync()
        => DialogHelper.DisplayAlert("Istatistiklerim",
            $"Toplam Puan: {TotalPoints}\nSeviye: {LevelName}\nCop Toplanan: {WasteCollected:F1} kg",
            "Tamam");

    [RelayCommand]
    public Task OpenCarbonAsync()
        => DialogHelper.DisplayAlert("Karbon Ayak Izim",
            $"Bu donemde {CarbonSaved:F1} kg CO2 tasarruf ettin. Detayli rapor yakinda.",
            "Tamam");

    [RelayCommand]
    public Task OpenAchievementsAsync()
        => DialogHelper.DisplayAlert("Basarimlarim", "Rozetler ve seviye ilerlemeleri Pasaport sekmesinde gosteriliyor.", "Tamam");

    [RelayCommand]
    public Task OpenHowItWorksAsync()
        => DialogHelper.DisplayAlert("Nasil Calisir?",
            "1) Yakindaki goleri ziyaret et ve check-in yap.\n2) Cop topla, fotograf gonder.\n3) Puan kazan, rozetler ac, indirim kuponlari al.",
            "Tamam");

    [RelayCommand]
    public Task OpenSupportAsync()
        => DialogHelper.DisplayAlert("Destek", "destek@egirsafe.app adresinden bize ulasabilirsin.", "Tamam");

    [RelayCommand]
    public async Task LogoutAsync()
    {
        bool confirm = await DialogHelper.DisplayAlert("Cikis", "Cikis yapmak istediginize emin misiniz?", "Evet", "Hayir");
        if (confirm)
        {
            await _authService.Logout();
            await DialogHelper.DisplayAlert("Bilgi", "Basariyla cikis yapildi.", "Tamam");
        }
    }
}
