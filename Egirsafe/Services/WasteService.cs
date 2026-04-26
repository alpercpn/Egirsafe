using Egirsafe.Helpers;
using Egirsafe.Models;

namespace Egirsafe.Services;

public class WasteService : IWasteService
{
    private readonly List<WasteCollection> _submissions = new();

    public Task<WasteSubmissionResult> SubmitWasteCollection(
        string userId, string photoPath, double latitude, double longitude,
        WasteSize estimatedSize, string description)
    {
        int points = estimatedSize switch
        {
            WasteSize.Small => Constants.WasteSmallPoints,
            WasteSize.Medium => Constants.WasteMediumPoints,
            WasteSize.Large => Constants.WasteLargePoints,
            _ => 0
        };

        double weight = estimatedSize switch
        {
            WasteSize.Small => 0.5,
            WasteSize.Medium => 2.0,
            WasteSize.Large => 4.0,
            _ => 0
        };

        var submission = new WasteCollection
        {
            Id = Guid.NewGuid().ToString(),
            UserId = userId,
            CollectedAt = DateTime.Now,
            Latitude = latitude,
            Longitude = longitude,
            PhotoUrl = photoPath,
            PhotoHash = Guid.NewGuid().ToString(),
            Description = description,
            EstimatedSize = estimatedSize,
            EstimatedWeight = weight,
            Status = WasteStatus.Pending,
            PointsEarned = points
        };

        _submissions.Add(submission);

        return Task.FromResult(new WasteSubmissionResult
        {
            Success = true,
            Message = "Bildiriminiz alindi. Moderator onayindan sonra puaniniz eklenecek.",
            SubmissionId = submission.Id
        });
    }

    public Task<List<WasteCollection>> GetPendingSubmissions(string userId)
        => Task.FromResult(_submissions.Where(w => w.UserId == userId && w.Status == WasteStatus.Pending).ToList());

    public Task<List<WasteCollection>> GetApprovedSubmissions(string userId)
        => Task.FromResult(_submissions.Where(w => w.UserId == userId && w.Status == WasteStatus.Approved).ToList());

    public Task<WasteStats> GetUserWasteStats(string userId)
    {
        var userSubs = _submissions.Where(w => w.UserId == userId).ToList();
        return Task.FromResult(new WasteStats
        {
            PendingCount = userSubs.Count(w => w.Status == WasteStatus.Pending),
            ApprovedCount = userSubs.Count(w => w.Status == WasteStatus.Approved),
            RejectedCount = userSubs.Count(w => w.Status == WasteStatus.Rejected),
            TotalWeight = userSubs.Where(w => w.Status == WasteStatus.Approved).Sum(w => w.EstimatedWeight),
            TotalPoints = userSubs.Where(w => w.Status == WasteStatus.Approved).Sum(w => w.PointsEarned)
        });
    }
}
