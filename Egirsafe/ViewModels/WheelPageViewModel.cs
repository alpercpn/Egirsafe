using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Egirsafe.Models;
using Egirsafe.Services;

namespace Egirsafe.ViewModels;

public partial class WheelPageViewModel : ObservableObject
{
    private readonly IWheelService _wheelService;
    private readonly IAuthService _authService;

    [ObservableProperty] private int remainingSpins;
    [ObservableProperty] private int totalTrees;
    [ObservableProperty] private bool canSpin;
    [ObservableProperty] private bool isSpinning;
    [ObservableProperty] private string statusText = "Carki cevirmek icin hazirsin!";

    public ObservableCollection<WheelPrize> Prizes { get; } = new();
    public ObservableCollection<UserWheelWin> RecentWins { get; } = new();

    public IWheelService WheelService => _wheelService;

    public WheelPageViewModel(IWheelService wheelService, IAuthService authService)
    {
        _wheelService = wheelService;
        _authService = authService;
        _wheelService.Changed += (_, _) => Refresh();

        foreach (var p in _wheelService.GetPrizes())
            Prizes.Add(p);

        Refresh();
    }

    private void Refresh()
    {
        var user = _authService.GetCurrentUser().GetAwaiter().GetResult();
        if (user is null) return;

        RemainingSpins = user.WheelSpins;
        TotalTrees = user.Trees;
        CanSpin = RemainingSpins > 0 && !IsSpinning;
        StatusText = RemainingSpins > 0
            ? $"{RemainingSpins} cevirme hakkin var!"
            : "Cevirme hakkin yok. Once Gelismis Agac yetistir!";

        RecentWins.Clear();
        foreach (var w in _wheelService.GetUserWins(user.Id).Take(5))
            RecentWins.Add(w);
    }

    partial void OnIsSpinningChanged(bool value) => CanSpin = !value && RemainingSpins > 0;

    public WheelSpinResult? Spin()
    {
        var user = _authService.GetCurrentUser().GetAwaiter().GetResult();
        if (user is null) return null;
        if (IsSpinning) return null;

        var result = _wheelService.Spin(user.Id);
        if (!result.Success)
        {
            StatusText = result.Message;
            return result;
        }

        IsSpinning = true;
        StatusText = "Cark donuyor...";
        return result;
    }

    public void OnSpinAnimationCompleted(WheelSpinResult result)
    {
        IsSpinning = false;
        if (result.Prize is not null)
            StatusText = $"🎉 {result.Prize.Title} - {result.Prize.BusinessName}";
        Refresh();
    }
}
