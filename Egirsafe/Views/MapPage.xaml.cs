using Egirsafe.ViewModels;

namespace Egirsafe.Views;

public partial class MapPage : ContentPage
{
    public MapPage(MapPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is MapPageViewModel vm)
            await vm.LoadLocationsCommand.ExecuteAsync(null);
    }
}
