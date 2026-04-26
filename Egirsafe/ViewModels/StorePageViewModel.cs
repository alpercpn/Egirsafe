using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Egirsafe.Helpers;
using Egirsafe.Models;
using Egirsafe.Services;

namespace Egirsafe.ViewModels;

public partial class StorePageViewModel : ObservableObject
{
    private readonly IAuthService _authService;

    [ObservableProperty] private int availablePoints;
    [ObservableProperty] private bool isLoading;
    [ObservableProperty] private string selectedTab = "Indirimler";

    public ObservableCollection<CouponItem> Coupons { get; } = new();
    public ObservableCollection<UserCoupon> MyCoupons { get; } = new();

    public StorePageViewModel(IAuthService authService)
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

            AvailablePoints = user.TotalPoints;

            var coupons = MockDataService.GetMockCoupons();
            Coupons.Clear();
            foreach (var c in coupons)
            {
                Coupons.Add(new CouponItem
                {
                    Coupon = c,
                    CanAfford = user.TotalPoints >= c.RequiredPoints,
                    PointsNeeded = Math.Max(0, c.RequiredPoints - user.TotalPoints),
                    RedeemCommand = RedeemCouponCommand
                });
            }
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    public async Task RedeemCouponAsync(string couponId)
    {
        var couponItem = Coupons.FirstOrDefault(c => c.Coupon.Id == couponId);
        if (couponItem == null) return;

        if (!couponItem.CanAfford)
        {
            await DialogHelper.DisplayAlert("Yetersiz Puan",
                $"{couponItem.PointsNeeded} puan daha gerekiyor.", "Tamam");
            return;
        }

        bool confirm = await DialogHelper.DisplayAlert("Kupon Al",
            $"{couponItem.Coupon.BusinessName} - {couponItem.Coupon.DiscountText}\n{couponItem.Coupon.RequiredPoints} puan harcanacak.",
            "Onayla", "Iptal");

        if (confirm)
        {
            var userCoupon = new UserCoupon
            {
                Id = Guid.NewGuid().ToString(),
                UserId = "user1",
                CouponId = couponId,
                PurchasedAt = DateTime.Now,
                ExpiresAt = DateTime.Now.AddDays(30),
                QRCodeData = $"EGIRSAFE-{couponId}-{DateTime.Now.Ticks}"
            };
            MyCoupons.Add(userCoupon);
            AvailablePoints -= couponItem.Coupon.RequiredPoints;

            await DialogHelper.DisplayAlert("Basarili!",
                "Kupon alindi! Kuponlarim sekmesinden gorebilirsin.", "Tamam");
        }
    }
}

public class CouponItem
{
    public Coupon Coupon { get; set; } = new();
    public bool CanAfford { get; set; }
    public int PointsNeeded { get; set; }
    public ICommand? RedeemCommand { get; set; }
}
