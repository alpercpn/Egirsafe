using Egirsafe.ViewModels;

namespace Egirsafe.Views;

public partial class StorePage : ContentPage
{
    public StorePage(StorePageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is StorePageViewModel vm)
            await vm.LoadDataCommand.ExecuteAsync(null);
    }
}
