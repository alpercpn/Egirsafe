namespace Egirsafe.Models;

public class User
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string ProfileImageUrl { get; set; } = string.Empty;

    // Klasik puan & seviye
    public int TotalPoints { get; set; }
    public int Level { get; set; } = 1;
    public List<string> BadgeIds { get; set; } = new();

    // Tohum ekonomisi (CLAUDE.md spec)
    public int Seeds { get; set; }          // Tohum
    public int CrackedSeeds { get; set; }   // Catlamis Tohum
    public int Saplings { get; set; }       // Fidan
    public int Trees { get; set; }          // Gelismis Agac
    public int WheelSpins { get; set; }     // Cark Hakki

    // Etki
    public double CarbonFootprintSaved { get; set; }
    public double WasteCollected { get; set; }
    public int TotalSteps { get; set; }
    public int TreesPlanted { get; set; }
    public int AnimalsHelped { get; set; }

    // Konum
    public double LastLatitude { get; set; }
    public double LastLongitude { get; set; }
    public DateTime LastLocationUpdate { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime LastActiveAt { get; set; } = DateTime.Now;
}
