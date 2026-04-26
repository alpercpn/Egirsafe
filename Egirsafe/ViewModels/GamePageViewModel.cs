using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Egirsafe.Helpers;
using Egirsafe.Models;
using Egirsafe.Services;

namespace Egirsafe.ViewModels;

public partial class GamePageViewModel : ObservableObject
{
    private readonly ISeedService _seedService;

    [ObservableProperty] private string? selectedTileId;
    [ObservableProperty] private string statusText = "Ayni kademe iki tohumu birlestir!";
    [ObservableProperty] private int totalTiles;
    [ObservableProperty] private int highestStageIndex;
    [ObservableProperty] private string highestStageName = "Tohum";
    [ObservableProperty] private string highestStageImage = "tohum.png";

    [ObservableProperty] private int comboCount;
    [ObservableProperty] private int grownTreesCount;
    [ObservableProperty] private int totalRewardPoints;
    [ObservableProperty] private string lastMergeText = "Henuz birlestirme yok";

    private double _gardenW, _gardenH;

    public ObservableCollection<SeedTileItem> Tiles { get; } = new();
    public ObservableCollection<StageProgressItem> StageProgress { get; } = new();

    public ISeedService SeedService => _seedService;

    public void SetGardenSize(double w, double h)
    {
        _gardenW = w;
        _gardenH = h;
        foreach (var t in Tiles) t.SetGardenSize(w, h);
    }

    public GamePageViewModel(ISeedService seedService)
    {
        _seedService = seedService;
        _seedService.Changed += (_, _) => Refresh();
        BuildStageProgress();
        Refresh();
    }

    public ICommand SharedTileTappedCommand => TileTappedCommand;

    private void BuildStageProgress()
    {
        StageProgress.Clear();
        for (int i = 0; i <= (int)SeedStage.GelismisAgac; i++)
        {
            var stage = (SeedStage)i;
            StageProgress.Add(new StageProgressItem
            {
                Stage = stage,
                Image = SeedStageInfo.GetImage(stage),
                Name = SeedStageInfo.GetName(stage),
                IsUnlocked = false
            });
        }
    }

    [RelayCommand]
    private void TileTapped(SeedTileItem? item)
    {
        if (item is null) return;

        // Aynı kareye tekrar dokunulursa seçimi kaldır
        if (SelectedTileId == item.Tile.Id)
        {
            SelectedTileId = null;
            UpdateSelections();
            StatusText = "Secim iptal edildi.";
            return;
        }

        if (SelectedTileId is null)
        {
            SelectedTileId = item.Tile.Id;
            UpdateSelections();
            StatusText = $"{item.Tile.StageName} secildi. Ayni kademede ikinciyi sec.";
            return;
        }

        if (_seedService.TryMerge(SelectedTileId, item.Tile.Id, out var merged) && merged is not null)
        {
            ComboCount++;
            var reward = SeedStageInfo.RewardPoints(merged.Stage);
            TotalRewardPoints += reward;
            if (merged.Stage == SeedStage.GelismisAgac)
                GrownTreesCount++;
            LastMergeText = $"+{reward} puan • {merged.StageName}";
            StatusText = $"Birlestin! {merged.StageName} olustu (+{reward} puan)";
            SelectedTileId = null;
        }
        else
        {
            StatusText = "Farkli kademeler birlestirilemez. Yeni secimini yap.";
            SelectedTileId = item.Tile.Id;
            UpdateSelections();
        }
    }

    [RelayCommand]
    private void DropSeed()
    {
        var seed = _seedService.AddSeed(SeedStage.Tohum);
        StatusText = $"Yeni {seed.StageName} dustu!";
    }

    [RelayCommand]
    private async Task CloseAsync()
    {
        var nav = Application.Current?.Windows[0].Page?.Navigation;
        if (nav is not null)
            await nav.PopModalAsync();
    }

    private void Refresh()
    {
        Tiles.Clear();
        foreach (var t in _seedService.GetTiles())
        {
            var item = new SeedTileItem { Tile = t, TapCommand = TileTappedCommand };
            item.SetGardenSize(_gardenW, _gardenH);
            Tiles.Add(item);
        }

        TotalTiles = Tiles.Count;

        var stages = _seedService.GetTiles().Select(t => t.Stage).ToList();
        var top = stages.DefaultIfEmpty(SeedStage.Tohum).Max();
        HighestStageIndex = (int)top + 1;
        HighestStageName = SeedStageInfo.GetName(top);
        HighestStageImage = SeedStageInfo.GetImage(top);

        // Kademe galerisi: o kademeye ulaşıldıysa veya altındaysa unlock
        foreach (var sp in StageProgress)
        {
            sp.IsUnlocked = (int)sp.Stage <= (int)top;
            sp.Count = stages.Count(s => s == sp.Stage);
        }

        UpdateSelections();
    }

    private void UpdateSelections()
    {
        foreach (var item in Tiles)
            item.IsSelected = item.Tile.Id == SelectedTileId;
    }
}

public partial class SeedTileItem : ObservableObject
{
    public const double LabelExtra = 14;

    [ObservableProperty] private bool isSelected;
    public SeedTile Tile { get; set; } = new();
    public ICommand? TapCommand { get; set; }
    public string Image => Tile.Image;
    public string StageName => Tile.StageName;
    public double Size => Tile.Size;
    public double Rotation => Tile.Rotation;

    private double _gardenW, _gardenH;

    public Rect Bounds
    {
        get
        {
            if (_gardenW <= 0 || _gardenH <= 0)
                return new Rect(-1000, -1000, Size, Size + LabelExtra);
            double cellW = _gardenW / SeedTile.GridSize;
            double cellH = _gardenH / SeedTile.GridSize;
            double cx = (Tile.Col + 0.5) * cellW;
            double cy = (Tile.Row + 0.5) * cellH;
            double w = Size;
            double h = Size + LabelExtra;
            return new Rect(cx - w / 2, cy - h / 2, w, h);
        }
    }

    public void SetGardenSize(double w, double h)
    {
        _gardenW = w;
        _gardenH = h;
        OnPropertyChanged(nameof(Bounds));
    }

    public void NotifyCellChanged() => OnPropertyChanged(nameof(Bounds));
}

public partial class StageProgressItem : ObservableObject
{
    [ObservableProperty] private bool isUnlocked;
    [ObservableProperty] private int count;
    public SeedStage Stage { get; set; }
    public string Image { get; set; } = "tohum.png";
    public string Name { get; set; } = "";

    public bool HasCount => Count > 0;

    partial void OnCountChanged(int value) => OnPropertyChanged(nameof(HasCount));
}
