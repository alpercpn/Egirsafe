namespace Egirsafe.Models;

public class WheelPrize
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Title { get; set; } = string.Empty;
    public string BusinessName { get; set; } = string.Empty;
    public string Icon { get; set; } = "🎁";
    public string ColorHex { get; set; } = "#43A047";
    public WheelPrizeType Type { get; set; }
    public int Weight { get; set; } = 10;     // dilim olasilik agirligi
    public int BonusValue { get; set; }       // tohum bonusu vs.
}

public enum WheelPrizeType
{
    Discount,
    FreeItem,
    Experience,
    SeedBonus,
    Jackpot
}

public class WheelSpinResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public WheelPrize? Prize { get; set; }
    public string CouponCode { get; set; } = string.Empty;
    public int RemainingSpins { get; set; }

    // Animasyon icin: kazanan dilime durmasi gereken aci (degree)
    public double TargetAngle { get; set; }
}

public class UserWheelWin
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string UserId { get; set; } = string.Empty;
    public WheelPrize Prize { get; set; } = new();
    public string CouponCode { get; set; } = string.Empty;
    public DateTime WonAt { get; set; } = DateTime.Now;
    public DateTime ExpiresAt { get; set; }
    public bool IsUsed { get; set; }
}
