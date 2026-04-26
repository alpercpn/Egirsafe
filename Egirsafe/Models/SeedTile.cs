namespace Egirsafe.Models;

public enum SeedStage
{
    Tohum = 0,
    CatlamisTohum = 1,
    Filiz = 2,
    Fidan = 3,
    KucukAgac = 4,
    GelismisAgac = 5
}

public static class SeedStageInfo
{
    public static string GetImage(SeedStage stage) => stage switch
    {
        SeedStage.Tohum => "tohum.png",
        SeedStage.CatlamisTohum => "catlamis_tohum.png",
        SeedStage.Filiz => "filiz.png",
        SeedStage.Fidan => "fidan.png",
        SeedStage.KucukAgac => "kucuk_agac.png",
        SeedStage.GelismisAgac => "gelismis_agac.png",
        _ => "tohum.png"
    };

    public static string GetName(SeedStage stage) => stage switch
    {
        SeedStage.Tohum => "Tohum",
        SeedStage.CatlamisTohum => "Catlamis Tohum",
        SeedStage.Filiz => "Filiz",
        SeedStage.Fidan => "Fidan",
        SeedStage.KucukAgac => "Kucuk Agac",
        SeedStage.GelismisAgac => "Gelismis Agac",
        _ => "Tohum"
    };

    public static int RewardPoints(SeedStage stage) => stage switch
    {
        SeedStage.Tohum => 10,
        SeedStage.CatlamisTohum => 25,
        SeedStage.Filiz => 60,
        SeedStage.Fidan => 140,
        SeedStage.KucukAgac => 320,
        SeedStage.GelismisAgac => 720,
        _ => 0
    };

    public static double Size(SeedStage stage) => stage switch
    {
        SeedStage.Tohum => 44,
        SeedStage.CatlamisTohum => 50,
        SeedStage.Filiz => 56,
        SeedStage.Fidan => 60,
        SeedStage.KucukAgac => 64,
        SeedStage.GelismisAgac => 70,
        _ => 50
    };
}

public class SeedTile
{
    public const int GridSize = 6;

    public string Id { get; set; } = Guid.NewGuid().ToString();
    public SeedStage Stage { get; set; } = SeedStage.Tohum;
    public DateTime EarnedAt { get; set; } = DateTime.Now;

    // 6x6 grid içindeki hücre konumu
    public int Row { get; set; }
    public int Col { get; set; }
    public double Rotation { get; set; }

    public string Image => SeedStageInfo.GetImage(Stage);
    public string StageName => SeedStageInfo.GetName(Stage);
    public double Size => SeedStageInfo.Size(Stage);
}
