using Egirsafe.Models;
using Egirsafe.Services;
using Egirsafe.ViewModels;

namespace Egirsafe.Views;

public partial class GamePage : ContentPage
{
    private const double DragThreshold = 8;

    // Pan durumunu element bazlı tut — overlap eden gesture'lar state'i bozmasın.
    private sealed class PanState
    {
        public double StartTranslationX;
        public double StartTranslationY;
        public bool DidDrag;
    }
    private readonly Dictionary<VisualElement, PanState> _panStates = new();

    // Sallanma animasyonunu drag sırasında durdurmak için bayrak.
    private readonly HashSet<VisualElement> _swaySuspended = new();

    public GamePage(GamePageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    private GamePageViewModel? Vm => BindingContext as GamePageViewModel;

    private void OnGardenSizeChanged(object? sender, EventArgs e)
    {
        if (sender is not VisualElement el) return;
        Vm?.SetGardenSize(el.Width, el.Height);
    }

    private async void OnTileLoaded(object? sender, EventArgs e)
    {
        if (sender is not VisualElement el) return;

        var startRotation = el.Rotation;
        el.Opacity = 0;
        el.TranslationY = -120;
        el.Scale = 0.4;

        try
        {
            await Task.WhenAll(
                el.FadeTo(1, 240, Easing.CubicOut),
                el.TranslateTo(0, 0, 460, Easing.BounceOut),
                el.ScaleTo(1, 320, Easing.SpringOut)
            );
        }
        catch { /* iptal edilirse görmezden gel */ }

        // Animasyon iptal edildiyse pozisyonun düzgün dinlenmesini garanti et.
        if (el.Parent is not null)
        {
            el.Opacity = 1;
            el.Scale = 1;
            el.TranslationX = 0;
            el.TranslationY = 0;
        }

        _ = SwayAsync(el, startRotation);
    }

    private async Task SwayAsync(VisualElement el, double baseRotation)
    {
        try
        {
            var rng = Random.Shared;
            await Task.Delay(rng.Next(0, 1500));
            while (el.Parent is not null)
            {
                if (_swaySuspended.Contains(el))
                {
                    await Task.Delay(200);
                    continue;
                }
                await el.RotateTo(baseRotation + 2.5, 1500, Easing.SinInOut);
                await el.RotateTo(baseRotation - 2.5, 1500, Easing.SinInOut);
                await el.RotateTo(baseRotation, 700, Easing.SinInOut);
                await Task.Delay(rng.Next(900, 2400));
            }
        }
        catch { }
    }

    private void OnTileTapped(object? sender, TappedEventArgs e)
    {
        if (sender is not VisualElement el) return;
        // Drag bittikten hemen sonra Tap firing oluyorsa yut.
        if (_panStates.TryGetValue(el, out var st) && st.DidDrag)
        {
            st.DidDrag = false;
            return;
        }
        if (el.BindingContext is not SeedTileItem item) return;
        item.TapCommand?.Execute(item);
    }

    private async void OnTilePan(object? sender, PanUpdatedEventArgs e)
    {
        if (sender is not VisualElement el) return;
        if (el.BindingContext is not SeedTileItem item) return;
        if (Vm is null) return;

        switch (e.StatusType)
        {
            case GestureStatus.Started:
                {
                    // Yüklenme veya sallanma animasyonu varsa kes — Translation'ın
                    // başlangıcını temiz bir 0,0'dan al.
                    Microsoft.Maui.Controls.ViewExtensions.CancelAnimations(el);
                    _swaySuspended.Add(el);

                    el.TranslationX = 0;
                    el.TranslationY = 0;
                    el.Opacity = 1;
                    el.Scale = 1;

                    var st = new PanState
                    {
                        StartTranslationX = 0,
                        StartTranslationY = 0,
                        DidDrag = false
                    };
                    _panStates[el] = st;

                    el.ZIndex = 99;
                    _ = el.ScaleTo(1.10, 120, Easing.CubicOut);
                    break;
                }

            case GestureStatus.Running:
                {
                    if (!_panStates.TryGetValue(el, out var st)) return;
                    if (Math.Abs(e.TotalX) > DragThreshold || Math.Abs(e.TotalY) > DragThreshold)
                        st.DidDrag = true;

                    el.TranslationX = st.StartTranslationX + e.TotalX;
                    el.TranslationY = st.StartTranslationY + e.TotalY;
                    break;
                }

            case GestureStatus.Completed:
            case GestureStatus.Canceled:
                {
                    _panStates.TryGetValue(el, out var st);
                    el.ZIndex = 0;

                    bool didDrag = st?.DidDrag ?? false;

                    if (didDrag && el.Parent is VisualElement parent
                        && parent.Width > 0 && parent.Height > 0)
                    {
                        double cellW = parent.Width / SeedTile.GridSize;
                        double cellH = parent.Height / SeedTile.GridSize;

                        // Mevcut hücre merkezi (piksel)
                        double curCx = (item.Tile.Col + 0.5) * cellW;
                        double curCy = (item.Tile.Row + 0.5) * cellH;

                        double newCx = curCx + e.TotalX;
                        double newCy = curCy + e.TotalY;

                        int newCol = (int)Math.Floor(newCx / cellW);
                        int newRow = (int)Math.Floor(newCy / cellH);

                        int oldRow = item.Tile.Row;
                        int oldCol = item.Tile.Col;

                        var result = Vm.SeedService.TryMove(item.Tile.Id, newRow, newCol);

                        if (result == MoveResult.Moved)
                        {
                            // Hücre değişti. NotifyCellChanged Bounds'u yeni hücreye taşır;
                            // görsel atlamayı önlemek için Translation'ı offset kadar
                            // azaltıp animasyonla 0'a çekiyoruz — toplam görsel pozisyon
                            // değişmiyor, kullanıcı pürüzsüz oturma görür.
                            double offsetX = (item.Tile.Col - oldCol) * cellW;
                            double offsetY = (item.Tile.Row - oldRow) * cellH;

                            el.TranslationX = e.TotalX - offsetX;
                            el.TranslationY = e.TotalY - offsetY;
                            item.NotifyCellChanged();

                            await Task.WhenAll(
                                el.TranslateTo(0, 0, 220, Easing.SpringOut),
                                el.ScaleTo(1.0, 220, Easing.SpringOut)
                            );
                        }
                        else if (result == MoveResult.Merged)
                        {
                            // Service Changed → Refresh → koleksiyon yeniden kurulur,
                            // bu element ağaçtan kalkacak; sadece güvenli sıfırlama yap.
                            el.TranslationX = 0;
                            el.TranslationY = 0;
                            el.Scale = 1.0;
                        }
                        else
                        {
                            // Rejected veya NoChange — eski hücreye yumuşak geri otur.
                            await Task.WhenAll(
                                el.TranslateTo(0, 0, 220, Easing.SpringOut),
                                el.ScaleTo(1.0, 220, Easing.SpringOut)
                            );
                        }
                    }
                    else
                    {
                        // Drag yapılmadı, küçük dokunuş — Translation/Scale'i sıfırla.
                        el.TranslationX = 0;
                        el.TranslationY = 0;
                        _ = el.ScaleTo(1.0, 140, Easing.SpringOut);
                    }

                    _swaySuspended.Remove(el);
                    // PanState'i tap'in didDrag'ı görmesi için kısa süre tut, sonra düş.
                    if (st is not null && !st.DidDrag)
                        _panStates.Remove(el);
                    else
                        _ = ClearPanStateAfterDelay(el);
                    break;
                }
        }
    }

    private async Task ClearPanStateAfterDelay(VisualElement el)
    {
        await Task.Delay(80);
        _panStates.Remove(el);
    }
}
