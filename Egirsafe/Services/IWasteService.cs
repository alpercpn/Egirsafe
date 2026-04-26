using Egirsafe.Models;

namespace Egirsafe.Services;

public interface IWasteService
{
    Task<WasteSubmissionResult> SubmitWasteCollection(
        string userId, string photoPath, double latitude, double longitude,
        WasteSize estimatedSize, string description);
    Task<List<WasteCollection>> GetPendingSubmissions(string userId);
    Task<List<WasteCollection>> GetApprovedSubmissions(string userId);
    Task<WasteStats> GetUserWasteStats(string userId);
}
