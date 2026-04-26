using Egirsafe.ViewModels;

namespace Egirsafe.Views;

public partial class WasteCollectionPage : ContentPage
{
    public WasteCollectionPage(WasteCollectionPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is WasteCollectionPageViewModel vm)
            await vm.LoadStatsCommand.ExecuteAsync(null);
    }
}
