using Egirsafe.Models;

namespace Egirsafe.Services;

public interface IWheelService
{
    IReadOnlyList<WheelPrize> GetPrizes();
    WheelSpinResult Spin(string userId);
    IReadOnlyList<UserWheelWin> GetUserWins(string userId);
    int GetRemainingSpins(string userId);

    event EventHandler? Changed;
}
