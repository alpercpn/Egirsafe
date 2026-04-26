namespace Egirsafe.Models;

public class DailyQuest
{
    public string Id { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public QuestType Type { get; set; }
    public QuestCategory Category { get; set; } = QuestCategory.Daily;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Points { get; set; }
    public int SeedReward { get; set; } = 1;

    // Ilerleme
    public double CurrentProgress { get; set; }
    public double TargetValue { get; set; } = 1;
    public string Unit { get; set; } = "";

    public bool IsCompleted { get; set; }
    public DateTime? CompletedAt { get; set; }

    public double Progress => TargetValue <= 0 ? 0 : Math.Clamp(CurrentProgress / TargetValue, 0, 1);
    public string ProgressText => string.IsNullOrEmpty(Unit)
        ? $"{CurrentProgress:0}/{TargetValue:0}"
        : $"{CurrentProgress:0}/{TargetValue:0} {Unit}";
}

public enum QuestType
{
    CheckIn,
    CollectWaste,
    LocalPurchase,
    InviteFriend,
    Steps,
    Exercise,
    Recycling,
    AnimalFeeding,
    PublicTransport,
    TreePlanting,
    Volunteering
}

public enum QuestCategory
{
    Daily,
    Environment,
    Health,
    Community,
    Event
}

public static class QuestCategoryInfo
{
    public static string Icon(QuestCategory c) => c switch
    {
        QuestCategory.Environment => "♻️",
        QuestCategory.Health => "💪",
        QuestCategory.Community => "❤️",
        QuestCategory.Event => "🌟",
        _ => "⚡"
    };

    public static string Name(QuestCategory c) => c switch
    {
        QuestCategory.Environment => "Cevre",
        QuestCategory.Health => "Saglik",
        QuestCategory.Community => "Toplum",
        QuestCategory.Event => "Etkinlik",
        _ => "Gunluk"
    };

    public static Color Color(QuestCategory c) => c switch
    {
        QuestCategory.Environment => Microsoft.Maui.Graphics.Color.FromArgb("#43A047"),
        QuestCategory.Health => Microsoft.Maui.Graphics.Color.FromArgb("#1E88E5"),
        QuestCategory.Community => Microsoft.Maui.Graphics.Color.FromArgb("#E53935"),
        QuestCategory.Event => Microsoft.Maui.Graphics.Color.FromArgb("#FB8C00"),
        _ => Microsoft.Maui.Graphics.Color.FromArgb("#2E7D52")
    };
}
