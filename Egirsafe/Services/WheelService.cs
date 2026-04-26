using Egirsafe.Models;

namespace Egirsafe.Services;

public class WheelService : IWheelService
{
    private readonly IAuthService _authService;
    private readonly Random _rng = new();
    private readonly List<WheelPrize> _prizes;
    private readonly List<UserWheelWin> _wins = new();

    public event EventHandler? Changed;

    public WheelService(IAuthService authService)
    {
        _authService = authService;
        _prizes = BuildPrizes();
    }

    private static List<WheelPrize> BuildPrizes() => new()
    {
        new() { Title = "%20 Indirim", BusinessName = "Gol Mutfagi", Icon = "🍽️", ColorHex = "#EF5350", Type = WheelPrizeType.Discount, Weight = 14 },
        new() { Title = "Ucretsiz Kahve", BusinessName = "Cafe Latte",  Icon = "☕", ColorHex = "#FFB300", Type = WheelPrizeType.FreeItem, Weight = 14 },
        new() { Title = "%15 Indirim", BusinessName = "Lavanta Otel",   Icon = "🏨", ColorHex = "#43A047", Type = WheelPrizeType.Discount, Weight = 12 },
        new() { Title = "Gol Turu",     BusinessName = "Doga Turlari",   Icon = "🛶", ColorHex = "#1E88E5", Type = WheelPrizeType.Experience, Weight = 8 },
        new() { Title = "%10 Indirim", BusinessName = "Yerel Ciftci",   Icon = "🌾", ColorHex = "#8E24AA", Type = WheelPrizeType.Discount, Weight = 14 },
        new() { Title = "5 Tohum",     BusinessName = "Bonus Tohum",    Icon = "🌰", ColorHex = "#26C6DA", Type = WheelPrizeType.SeedBonus, Weight = 16, BonusValue = 5 },
        new() { Title = "%25 Bisiklet", BusinessName = "Bike Rental",   Icon = "🚲", ColorHex = "#7CB342", Type = WheelPrizeType.Discount, Weight = 10 },
        new() { Title = "JACKPOT",     BusinessName = "Konaklama",      Icon = "🌟", ColorHex = "#FF7043", Type = WheelPrizeType.Jackpot,  Weight = 2 }
    };

    public IReadOnlyList<WheelPrize> GetPrizes() => _prizes.AsReadOnly();

    public int GetRemainingSpins(string userId)
    {
        var user = _authService.GetCurrentUser().GetAwaiter().GetResult();
        return user?.WheelSpins ?? 0;
    }

    public WheelSpinResult Spin(string userId)
    {
        var user = _authService.GetCurrentUser().GetAwaiter().GetResult();
        if (user is null)
            return new WheelSpinResult { Success = false, Message = "Kullanici bulunamadi." };

        if (user.WheelSpins <= 0)
            return new WheelSpinResult { Success = false, Message = "Cark hakkin yok. Once Gelismis Agac yetistir!" };

        // Agirlikli rastgele secim
        int totalWeight = _prizes.Sum(p => p.Weight);
        int roll = _rng.Next(totalWeight);
        int cum = 0;
        WheelPrize selected = _prizes[0];
        int selectedIndex = 0;
        for (int i = 0; i < _prizes.Count; i++)
        {
            cum += _prizes[i].Weight;
            if (roll < cum)
            {
                selected = _prizes[i];
                selectedIndex = i;
                break;
            }
        }

        // Kazanan dilime gelecek hedef aci (tepedeki ibre 12 yonunde duracak)
        double sliceAngle = 360.0 / _prizes.Count;
        double sliceCenter = (selectedIndex + 0.5) * sliceAngle;
        // Tepe ibresi 0deg'de varsayalim. Cark soldan saga doner; kazanan dilim
        // tepeye gelmesi icin -sliceCenter'a kadar dondur, ustune en az 4 tam tur ekle.
        double targetAngle = 360 * 5 - sliceCenter + (_rng.NextDouble() - 0.5) * (sliceAngle * 0.4);

        // Bonus uygula
        if (selected.Type == WheelPrizeType.SeedBonus)
            user.Seeds += selected.BonusValue;

        user.WheelSpins--;

        var win = new UserWheelWin
        {
            UserId = userId,
            Prize = selected,
            CouponCode = $"EGIR-{_rng.Next(1000, 9999)}-{DateTime.Now:MMdd}",
            WonAt = DateTime.Now,
            ExpiresAt = DateTime.Now.AddDays(30)
        };
        _wins.Insert(0, win);
        Changed?.Invoke(this, EventArgs.Empty);

        return new WheelSpinResult
        {
            Success = true,
            Message = "Tebrikler!",
            Prize = selected,
            CouponCode = win.CouponCode,
            RemainingSpins = user.WheelSpins,
            TargetAngle = targetAngle
        };
    }

    public IReadOnlyList<UserWheelWin> GetUserWins(string userId)
        => _wins.Where(w => w.UserId == userId).ToList().AsReadOnly();
}
