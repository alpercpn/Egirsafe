using Egirsafe.Models;

namespace Egirsafe.Services;

public interface ISeedService
{
    IReadOnlyList<SeedTile> GetTiles();
    SeedTile AddSeed(SeedStage stage = SeedStage.Tohum);
    bool TryMerge(string idA, string idB, out SeedTile? merged);
    MoveResult TryMove(string id, int targetRow, int targetCol);
    void Clear();
    int CountByStage(SeedStage stage);
    event EventHandler? Changed;
}
