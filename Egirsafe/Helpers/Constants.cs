namespace Egirsafe.Helpers;

public static class Constants
{
    // Check-in
    public const double CheckInRadiusMeters = 100;
    public const double GeofenceRadiusMeters = 500;
    public const int MaxDailyCheckIns = 10;
    public const int BaseCheckInPoints = 25;

    // Waste collection
    public const int WasteSmallPoints = 25;
    public const int WasteMediumPoints = 50;
    public const int WasteLargePoints = 100;
    public const int MaxDailyWasteReports = 3;

    // Crowd multipliers
    public const double LowCrowdMultiplier = 1.6;
    public const double MediumCrowdMultiplier = 1.2;
    public const double NormalCrowdMultiplier = 1.0;
    public const int LowCrowdThreshold = 40;
    public const int MediumCrowdThreshold = 60;

    // Levels
    public static readonly (int MinPoints, string Name)[] Levels = new[]
    {
        (0, "Kesfedici"),
        (100, "Gezgin"),
        (300, "Aktivist"),
        (600, "Koruyucu"),
        (1000, "Efsane"),
        (2000, "Egirdir Kahramani")
    };

    // Carbon footprint (kg CO2 per km)
    public const double CarCarbonPerKm = 0.120;
    public const double BusCarbonPerKm = 0.040;
    public const double BikeCarbonPerKm = 0.0;

    // Carbon savings per kg waste
    public const double PlasticCarbonSavingPerKg = 1.2;
    public const double GlassCarbonSavingPerKg = 0.3;
    public const double GeneralCarbonSavingPerKg = 0.8;
}
