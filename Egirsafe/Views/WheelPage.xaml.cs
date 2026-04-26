using Egirsafe.Helpers;
using Egirsafe.ViewModels;

namespace Egirsafe.Views;

public partial class WheelPage : ContentPage
{
    private readonly WheelDrawable _drawable = new();
    private double _currentRotation;

    public WheelPage(WheelPageViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;

        _drawable.Prizes = vm.Prizes.ToList();
        WheelView.Drawable = _drawable;
    }

    private async void OnSpinTapped(object? sender, TappedEventArgs e)
    {
        if (BindingContext is not WheelPageViewModel vm) return;
        if (vm.IsSpinning || !vm.CanSpin) return;

        var result = vm.Spin();
        if (result is null || !result.Success || result.Prize is null)
        {
            await DialogHelper.DisplayAlert("Cark Hakki Yok",
                "Once Gelismis Agac yetistirip cark hakki kazan!", "Tamam");
            return;
        }

        // Animasyonu hedef aciya gotur
        double startRotation = _currentRotation;
        double targetRotation = startRotation + (result.TargetAngle % 360) + 360 * 4;

        // Tam tur sayisini ekleyerek pürüzsüz uzun donus uretelim
        if (targetRotation - startRotation < 720)
            targetRotation += 720;

        _currentRotation = targetRotation;

        // Hafif tasme + geri yaylanma efekti
        await WheelView.RotateTo(targetRotation, 3200, Easing.CubicOut);

        // Kazanma efekti
        await Task.WhenAll(
            WheelView.ScaleTo(1.04, 180, Easing.CubicOut),
            WheelView.ScaleTo(1.0, 180, Easing.CubicIn)
        );

        vm.OnSpinAnimationCompleted(result);

        // Kazanma popup
        var msg = $"🎉 TEBRIKLER!\n\n{result.Prize.Icon}  {result.Prize.Title}\n{result.Prize.BusinessName}\n\nKupon kodu: {result.CouponCode}\nGecerlilik: 30 gun";
        await DialogHelper.DisplayAlert("Kazandın!", msg, "Harika!");
    }
}
