using Egirsafe.Models;

namespace Egirsafe.Services;

public class SeedService : ISeedService
{
    private readonly List<SeedTile> _tiles = new();
    private readonly Random _rng = new();

    public event EventHandler? Changed;

    public SeedService()
    {
        AddInitial(SeedStage.Tohum, 4);
        AddInitial(SeedStage.CatlamisTohum, 2);
        AddInitial(SeedStage.Filiz, 1);
        AddInitial(SeedStage.Fidan, 1);
    }

    private void AddInitial(SeedStage stage, int count)
    {
        for (int i = 0; i < count; i++)
        {
            var tile = NewTile(stage);
            if (tile is not null) _tiles.Add(tile);
        }
    }

    private SeedTile? NewTile(SeedStage stage)
    {
        var cell = FindEmptyCell();
        if (cell is null) return null;
        return new SeedTile
        {
            Stage = stage,
            Row = cell.Value.row,
            Col = cell.Value.col,
            Rotation = (_rng.NextDouble() - 0.5) * 14
        };
    }

    private (int row, int col)? FindEmptyCell(int? preferRow = null, int? preferCol = null)
    {
        // Önce tercih edilen hücre etrafında ara, sonra tüm hücreleri rastgele dene
        var occupied = new HashSet<(int, int)>(_tiles.Select(t => (t.Row, t.Col)));

        if (preferRow.HasValue && preferCol.HasValue
            && !occupied.Contains((preferRow.Value, preferCol.Value)))
            return (preferRow.Value, preferCol.Value);

        var all = new List<(int, int)>();
        for (int r = 0; r < SeedTile.GridSize; r++)
            for (int c = 0; c < SeedTile.GridSize; c++)
                if (!occupied.Contains((r, c)))
                    all.Add((r, c));

        if (all.Count == 0) return null;
        return all[_rng.Next(all.Count)];
    }

    public IReadOnlyList<SeedTile> GetTiles() => _tiles.AsReadOnly();

    public SeedTile AddSeed(SeedStage stage = SeedStage.Tohum)
    {
        var tile = NewTile(stage);
        if (tile is null)
            return new SeedTile { Stage = stage }; // bahçe dolu, dummy
        _tiles.Add(tile);
        Changed?.Invoke(this, EventArgs.Empty);
        return tile;
    }

    public bool TryMerge(string idA, string idB, out SeedTile? merged)
    {
        merged = null;
        if (idA == idB) return false;

        var a = _tiles.FirstOrDefault(t => t.Id == idA);
        var b = _tiles.FirstOrDefault(t => t.Id == idB);
        if (a is null || b is null) return false;
        if (a.Stage != b.Stage) return false;
        if (a.Stage == SeedStage.GelismisAgac) return false;

        var nextStage = a.Stage + 1;
        var keepRow = b.Row; var keepCol = b.Col; // ikinci dokunulan hücrede oluşsun

        _tiles.Remove(a);
        _tiles.Remove(b);

        merged = new SeedTile
        {
            Stage = nextStage,
            Row = keepRow,
            Col = keepCol,
            Rotation = (_rng.NextDouble() - 0.5) * 14
        };
        _tiles.Add(merged);
        Changed?.Invoke(this, EventArgs.Empty);
        return true;
    }

    /// <summary>
    /// Sürükleme sonucu hücreye taşıma. Boşsa taşır, doluysa aynı kademe ise birleştirir.
    /// </summary>
    public MoveResult TryMove(string id, int targetRow, int targetCol)
    {
        targetRow = Math.Clamp(targetRow, 0, SeedTile.GridSize - 1);
        targetCol = Math.Clamp(targetCol, 0, SeedTile.GridSize - 1);

        var tile = _tiles.FirstOrDefault(t => t.Id == id);
        if (tile is null) return MoveResult.Rejected;

        if (tile.Row == targetRow && tile.Col == targetCol)
            return MoveResult.NoChange;

        var occupant = _tiles.FirstOrDefault(t => t.Row == targetRow && t.Col == targetCol && t.Id != id);
        if (occupant is null)
        {
            tile.Row = targetRow;
            tile.Col = targetCol;
            // Pozisyon değişti — Refresh tetiklemiyoruz (collection-rebuild olmasın);
            // çağıran taraf etkilenen item.NotifyCellChanged() ile sadece o tile'ı günceller.
            return MoveResult.Moved;
        }

        // Doluysa: aynı kademe ve en üst değil → otomatik birleştir
        if (occupant.Stage == tile.Stage && tile.Stage != SeedStage.GelismisAgac)
        {
            if (TryMerge(tile.Id, occupant.Id, out _))
                return MoveResult.Merged;
        }

        return MoveResult.Rejected;
    }

    public void Clear()
    {
        _tiles.Clear();
        Changed?.Invoke(this, EventArgs.Empty);
    }

    public int CountByStage(SeedStage stage) => _tiles.Count(t => t.Stage == stage);
}

public enum MoveResult { Moved, Merged, NoChange, Rejected }
